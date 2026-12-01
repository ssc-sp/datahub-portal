import importlib
import os
import sys
import types
import unittest
from pathlib import Path
from unittest import mock


ROOT = Path(__file__).resolve().parents[1]


class DatabricksUtilsUnityCatalogTests(unittest.TestCase):
    def setUp(self) -> None:
        self._install_stub_modules()
        sys.path.insert(0, str(ROOT))
        sys.modules.pop("lib.databricks_utils", None)
        self.databricks_utils = importlib.import_module("lib.databricks_utils")

    def tearDown(self) -> None:
        sys.modules.pop("lib.databricks_utils", None)

    def _install_stub_modules(self) -> None:
        databricks_module = types.ModuleType("databricks")
        sdk_module = types.ModuleType("databricks.sdk")
        service_module = types.ModuleType("databricks.sdk.service")
        iam_module = types.ModuleType("databricks.sdk.service.iam")
        catalog_module = types.ModuleType("databricks.sdk.service.catalog")
        workspace_module = types.ModuleType("databricks.sdk.service.workspace")

        class WorkspaceClient:  # pragma: no cover - simple stub
            pass

        class ComplexValue:  # pragma: no cover - simple stub
            def __init__(self, **kwargs):
                self.kwargs = kwargs

        class Grant:  # pragma: no cover - simple stub
            def __init__(self, **kwargs):
                self.kwargs = kwargs
                self.principal = kwargs.get("principal")
                self.privileges = kwargs.get("privileges")

            def as_dict(self):
                return self.kwargs

        class PermissionsChange:  # pragma: no cover - simple stub
            def __init__(self, **kwargs):
                self.kwargs = kwargs
                self.principal = kwargs.get("principal")
                self.add = kwargs.get("add")
                self.remove = kwargs.get("remove")

            def as_dict(self):
                return self.kwargs

        class Privilege:  # pragma: no cover - simple stub
            ALL_PRIVILEGES = "ALL_PRIVILEGES"
            DATA_EDITOR = "DATA_EDITOR"
            DATA_READER = "DATA_READER"
            USE_CATALOG = "USE_CATALOG"

        class AzureKeyVaultSecretScopeMetadata:  # pragma: no cover - simple stub
            def __init__(self, **kwargs):
                self.kwargs = kwargs

        class ScopeBackendType:  # pragma: no cover - simple stub
            AZURE_KEYVAULT = "AZURE_KEYVAULT"

        sdk_module.WorkspaceClient = WorkspaceClient
        iam_module.ComplexValue = ComplexValue
        catalog_module.Grant = Grant
        catalog_module.PermissionsChange = PermissionsChange
        catalog_module.Privilege = Privilege
        workspace_module.AzureKeyVaultSecretScopeMetadata = AzureKeyVaultSecretScopeMetadata
        workspace_module.ScopeBackendType = ScopeBackendType
        service_module.iam = iam_module
        service_module.catalog = catalog_module
        service_module.workspace = workspace_module
        sdk_module.service = service_module
        databricks_module.sdk = sdk_module

        sys.modules["databricks"] = databricks_module
        sys.modules["databricks.sdk"] = sdk_module
        sys.modules["databricks.sdk.service"] = service_module
        sys.modules["databricks.sdk.service.iam"] = iam_module
        sys.modules["databricks.sdk.service.catalog"] = catalog_module
        sys.modules["databricks.sdk.service.workspace"] = workspace_module

        azkv_utils_module = types.ModuleType("lib.azkeyvault_utils")
        sys.modules["lib.azkeyvault_utils"] = azkv_utils_module

        constants_module = types.ModuleType("lib.constants")
        sys.modules["lib.constants"] = constants_module

    def test_get_workspace_client_uses_azure_databricks_host(self) -> None:
        captured = {}

        class CapturingWorkspaceClient:
            def __init__(self, **kwargs):
                captured.update(kwargs)

        original_workspace_client = self.databricks_utils.WorkspaceClient
        self.databricks_utils.WorkspaceClient = CapturingWorkspaceClient

        try:
            with mock.patch.dict(
                os.environ,
                {
                    "AzureClientSecret": "secret",
                    "AzureClientId": "client-id",
                    "AzureTenantId": "tenant-id",
                },
                clear=False,
            ):
                self.databricks_utils.get_workspace_client("https://adb-123.azuredatabricks.net")
        finally:
            self.databricks_utils.WorkspaceClient = original_workspace_client

        self.assertEqual(captured["host"], "https://adb-123.azuredatabricks.net")
        self.assertNotIn("azure_environment", captured)
        self.assertEqual(captured["auth_type"], "azure-client-secret")

    def test_get_workspace_client_rejects_non_azure_host(self) -> None:
        with mock.patch.dict(
            os.environ,
            {
                "AzureClientSecret": "secret",
                "AzureClientId": "client-id",
                "AzureTenantId": "tenant-id",
            },
            clear=False,
        ):
            with self.assertRaisesRegex(ValueError, "Azure Databricks workspace host"):
                self.databricks_utils.get_workspace_client("https://adb-123.cloud.databricks.com")

    def test_get_unity_catalog_role_lookup_uses_definition_mapping_only(self) -> None:
        with mock.patch.dict(
            os.environ,
            {
                "DATABRICKS_UC_OWNER_PRINCIPAL": "owner-override",
                "DATABRICKS_UC_ADMIN_PRINCIPAL": "admin-override",
                "DATABRICKS_UC_USER_PRINCIPAL": "user-override",
                "DATABRICKS_UC_GUEST_PRINCIPAL": "guest-override",
            },
            clear=False,
        ):
            role_lookup = self.databricks_utils.get_unity_catalog_role_lookup()

        self.assertEqual(
            {
                "Owner": "admins",
                "Admin": "admins",
                "User": "project_users",
                "Guest": "project_guest",
            },
            role_lookup,
        )

    def test_synchronize_unity_catalog_permissions_applies_user_email_based_grants(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(
                            external_id="owner-id",
                            user_name="owner@example.com",
                            emails=[types.SimpleNamespace(value="owner@example.com")],
                        ),
                        types.SimpleNamespace(
                            external_id="user-id",
                            user_name="user@example.com",
                            emails=[types.SimpleNamespace(value="user@example.com")],
                        ),
                    ]
                )
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "owner@example.com", "Role": "Owner", "ObjectId": "owner-id"},
                    {"Email": "user@example.com", "Role": "User", "ObjectId": "user-id"},
                ],
            }
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertGreaterEqual(len(workspace_client.grants.calls), 2)
        principals = set()
        for call in workspace_client.grants.calls:
            changes = call["changes"]
            self.assertTrue(changes)
            for change in changes:
                principal = change["principal"] if isinstance(change, dict) else change.principal
                principals.add(principal)
                payload = change if isinstance(change, dict) else change.as_dict()
                self.assertIn("add", payload)
        self.assertIn("owner@example.com", principals)
        self.assertIn("user@example.com", principals)

    def test_unity_catalog_role_presets_are_mapped_as_requested(self) -> None:
        owner_preset, owner_privileges = self.databricks_utils._resolve_unity_catalog_privileges_for_role("Owner")
        guest_preset, guest_privileges = self.databricks_utils._resolve_unity_catalog_privileges_for_role("Guest")
        admin_preset, admin_privileges = self.databricks_utils._resolve_unity_catalog_privileges_for_role("Admin")
        unknown_preset, unknown_privileges = self.databricks_utils._resolve_unity_catalog_privileges_for_role("Contractor")

        self.assertEqual("ALL_PRIVILEGES", owner_preset)
        self.assertEqual(["ALL_PRIVILEGES"], owner_privileges)

        self.assertEqual("DATA_READER", guest_preset)
        self.assertEqual(
            ["USE_CATALOG", "BROWSE", "USE_SCHEMA", "EXECUTE", "READ_VOLUME", "SELECT"],
            guest_privileges,
        )

        self.assertEqual("DATA_EDITOR", admin_preset)
        self.assertEqual(
            [
                "USE_CATALOG",
                "CREATE_SCHEMA",
                "BROWSE",
                "APPLY_TAG",
                "USE_SCHEMA",
                "EXECUTE",
                "READ_VOLUME",
                "SELECT",
                "MODIFY",
                "WRITE_VOLUME",
                "CREATE_FUNCTION",
                "CREATE_MATERIALIZED_VIEW",
                "CREATE_MODEL",
                "CREATE_TABLE",
                "CREATE_VOLUME",
            ],
            admin_privileges,
        )

        self.assertIsNone(unknown_preset)
        self.assertIsNone(unknown_privileges)

    def test_synchronize_unity_catalog_permissions_uses_owner_and_guest_presets(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return [
                    types.SimpleNamespace(
                        principal=principal,
                        privileges=["USE_CATALOG", "READ_FILES"],
                    )
                ]

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(
                            external_id="owner-id",
                            user_name="owner@example.com",
                            emails=[types.SimpleNamespace(value="owner@example.com")],
                        ),
                        types.SimpleNamespace(
                            external_id="guest-id",
                            user_name="guest@example.com",
                            emails=[types.SimpleNamespace(value="guest@example.com")],
                        ),
                    ]
                )
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "owner@example.com", "Role": "Owner", "ObjectId": "owner-id"},
                    {"Email": "guest@example.com", "Role": "Guest", "ObjectId": "guest-id"},
                ],
            }
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertEqual(4, len(workspace_client.grants.calls))

        owner_revoke = workspace_client.grants.calls[0]["changes"][0]
        owner_apply = workspace_client.grants.calls[1]["changes"][0]
        guest_revoke = workspace_client.grants.calls[2]["changes"][0]
        guest_apply = workspace_client.grants.calls[3]["changes"][0]

        self.assertEqual(["USE_CATALOG", "READ_FILES"], owner_revoke.remove)
        self.assertEqual(["ALL_PRIVILEGES"], owner_apply.add)
        self.assertEqual(["USE_CATALOG", "READ_FILES"], guest_revoke.remove)
        self.assertEqual(
            ["USE_CATALOG", "BROWSE", "USE_SCHEMA", "EXECUTE", "READ_VOLUME", "SELECT"],
            guest_apply.add,
        )

    def test_synchronize_unity_catalog_permissions_removes_grants_for_unmapped_role(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return [
                    types.SimpleNamespace(
                        principal=principal,
                        privileges=["USE_CATALOG", "SELECT"],
                    )
                ]

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(
                            external_id="contractor-id",
                            user_name="contractor@example.com",
                            emails=[types.SimpleNamespace(value="contractor@example.com")],
                        ),
                    ]
                )
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "contractor@example.com", "Role": "Contractor", "ObjectId": "contractor-id"},
                ],
            }
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertEqual(1, len(workspace_client.grants.calls))
        revoke_change = workspace_client.grants.calls[0]["changes"][0]
        self.assertEqual(["USE_CATALOG", "SELECT"], revoke_change.remove)
        self.assertIsNone(revoke_change.add)

    def test_synchronize_unity_catalog_permissions_uses_admin_user_email(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(
                            external_id="admin-id",
                            user_name="admin@example.com",
                            emails=[types.SimpleNamespace(value="admin@example.com")],
                        )
                    ]
                )
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "admin@example.com", "Role": "Admin", "ObjectId": "admin-id"},
                ],
            }
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertGreaterEqual(len(workspace_client.grants.calls), 1)
        principals = set()
        for call in workspace_client.grants.calls:
            for change in call["changes"]:
                principals.add(change["principal"] if isinstance(change, dict) else change.principal)

        self.assertIn("admin@example.com", principals)

    def test_synchronize_unity_catalog_permissions_falls_back_to_definition_email_when_workspace_user_missing(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(list=lambda: [])
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "admin@example.com", "Role": "Admin", "ObjectId": "admin-id"},
                ],
            }
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertGreaterEqual(len(workspace_client.grants.calls), 1)
        principals = set()
        for call in workspace_client.grants.calls:
            for change in call["changes"]:
                principals.add(change["principal"] if isinstance(change, dict) else change.principal)

        self.assertIn("admin@example.com", principals)

    def test_synchronize_unity_catalog_permissions_does_not_iterate_schemas(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FailingSchemasAPI:
            def list(self, *args, **kwargs):
                raise AssertionError("schemas.list should not be called")

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(
                            external_id="admin-id",
                            user_name="admin@example.com",
                            emails=[types.SimpleNamespace(value="admin@example.com")],
                        )
                    ]
                )
                self.schemas = FailingSchemasAPI()
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "AppData": {"DatabricksCatalogName": "demo_catalog"},
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "admin@example.com", "Role": "Admin", "ObjectId": "admin-id"},
                ],
            },
        }

        self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertGreaterEqual(len(workspace_client.grants.calls), 1)
        self.assertTrue(all(call.get("securable_type") == "catalog" for call in workspace_client.grants.calls))

    def test_synchronize_unity_catalog_permissions_raises_when_catalog_unresolved(self) -> None:
        class FakeGrantAPI:
            def __init__(self) -> None:
                self.calls = []

            def list(self, securable_type, full_name, principal=None):
                return []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self) -> None:
                self.groups = types.SimpleNamespace(list=lambda: [])
                self.users = types.SimpleNamespace(list=lambda: [])
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        definition_json = {
            "Workspace": {
                "Acronym": "demo",
                "Users": [
                    {"Email": "admin@example.com", "Role": "Admin", "ObjectId": "admin-id"},
                ],
            },
            "AppData": {},
        }

        with self.assertRaisesRegex(ValueError, "Unable to resolve Unity Catalog name"):
            self.databricks_utils.synchronize_unity_catalog_permissions(definition_json, workspace_client)

        self.assertEqual([], workspace_client.grants.calls)

    def test_synchronize_workspace_users_reuses_existing_user_by_email_case_insensitive(self) -> None:
        class FakeWorkspaceUser:
            def __init__(self, user_name, external_id, groups=None):
                self.user_name = user_name
                self.external_id = external_id
                self.groups = groups
                self.id = "workspace-user-1"
                self.emails = [types.SimpleNamespace(value=user_name)]

        class FakeUsersAPI:
            def __init__(self):
                self.created = []
                self.deleted = []

            def list(self):
                return [FakeWorkspaceUser("Erik.Putrycz@SSC-SPC.GC.CA", "different-external-id", groups=[])]

            def create(self, **kwargs):
                self.created.append(kwargs)
                return kwargs

            def update(self, **kwargs):
                return kwargs

        class FakeWorkspaceClient:
            def __init__(self):
                self.users = FakeUsersAPI()
                self.groups = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(display_name="project_lead", id="lead-id"),
                        types.SimpleNamespace(display_name="admins", id="admin-id"),
                        types.SimpleNamespace(display_name="project_users", id="users-id"),
                    ]
                )
                self.api_client = types.SimpleNamespace(do=lambda *_args, **_kwargs: None)

        definition_json = {
            "Workspace": {
                "Users": [
                    {"Email": "erik.putrycz@ssc-spc.gc.ca", "Role": "Owner", "ObjectId": "owner-id"}
                ]
            }
        }

        workspace_client = FakeWorkspaceClient()
        original_create = self.databricks_utils.create_new_user_in_workspace
        self.databricks_utils.create_new_user_in_workspace = lambda *_args, **_kwargs: (_ for _ in ()).throw(AssertionError("user should not be created when same email exists"))

        try:
            self.databricks_utils.synchronize_workspace_users(definition_json, workspace_client)
        finally:
            self.databricks_utils.create_new_user_in_workspace = original_create

        self.assertEqual([], workspace_client.users.created)

    def test_apply_unity_catalog_grant_uses_api_payload_objects(self) -> None:
        class FakeGrantAPI:
            def __init__(self):
                self.calls = []

            def update(self, **kwargs):
                self.calls.append(kwargs)

        class FakeWorkspaceClient:
            def __init__(self):
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()
        self.databricks_utils.apply_unity_catalog_grant(
            workspace_client,
            "catalog",
            "demo",
            "project_lead",
            ["USE_CATALOG"],
        )

        self.assertEqual(1, len(workspace_client.grants.calls))
        self.assertEqual(1, len(workspace_client.grants.calls[0]["changes"]))

        change = workspace_client.grants.calls[0]["changes"][0]
        self.assertTrue(hasattr(change, "principal"))
        self.assertEqual("project_lead", change.principal)
        self.assertEqual(["USE_CATALOG"], change.add)
        self.assertEqual({"principal": "project_lead", "add": ["USE_CATALOG"]}, change.as_dict())

    def test_apply_unity_catalog_grant_reraises_update_errors(self) -> None:
        class FakeGrantAPI:
            def update(self, **kwargs):
                raise RuntimeError("grant update failed")

        class FakeWorkspaceClient:
            def __init__(self):
                self.grants = FakeGrantAPI()

        workspace_client = FakeWorkspaceClient()

        with self.assertRaisesRegex(RuntimeError, "grant update failed"):
            self.databricks_utils.apply_unity_catalog_grant(
                workspace_client,
                "catalog",
                "demo",
                "project_lead",
                ["USE_CATALOG"],
            )

    def test_build_catalog_permissions_change_normalizes_string_privileges(self) -> None:
        change = self.databricks_utils._build_catalog_permissions_change(
            principal="project_lead",
            add=["USE_CATALOG"],
        )

        self.assertEqual(["USE_CATALOG"], change.add)
        self.assertEqual({"principal": "project_lead", "add": ["USE_CATALOG"]}, change.as_dict())

    def test_get_unity_catalog_targets_uses_current_metastore(self) -> None:
        class FakeWorkspaceClient:
            def __init__(self):
                self.metastores = types.SimpleNamespace(
                    current=lambda: types.SimpleNamespace(default_catalog_name="workspace-metastore")
                )

        definition_json = {"Workspace": {"Acronym": "demo"}}

        catalog_name = self.databricks_utils.get_unity_catalog_targets(
            definition_json,
            FakeWorkspaceClient(),
        )

        self.assertEqual("workspace-metastore", catalog_name)

    def test_get_unity_catalog_targets_prefers_explicit_catalog_override(self) -> None:
        class FakeWorkspaceClient:
            def __init__(self):
                self.metastores = types.SimpleNamespace(
                    current=lambda: types.SimpleNamespace(name="workspace-metastore")
                )

        definition_json = {
            "Workspace": {"Acronym": "demo"},
            "AppData": {"DatabricksCatalogName": "explicit-catalog"},
        }

        catalog_name = self.databricks_utils.get_unity_catalog_targets(
            definition_json,
            FakeWorkspaceClient(),
        )

        self.assertEqual("explicit-catalog", catalog_name)

    def test_get_unity_catalog_targets_ignores_non_default_catalog_fields(self) -> None:
        class FakeWorkspaceClient:
            def __init__(self):
                self.metastores = types.SimpleNamespace(
                    current=lambda: types.SimpleNamespace(
                        metastore_id="meta-123",
                        default_catalog_name=None,
                        catalog_name="legacy-catalog-name",
                        name="legacy-metastore-name",
                    ),
                )

        definition_json = {"Workspace": {"Acronym": "demo"}}

        with self.assertRaisesRegex(ValueError, "Unable to resolve Unity Catalog name"):
            self.databricks_utils.get_unity_catalog_targets(definition_json, FakeWorkspaceClient())

    def test_get_unity_catalog_targets_raises_when_unresolved(self) -> None:
        class FakeWorkspaceClient:
            def __init__(self):
                self.metastores = types.SimpleNamespace(
                    current=lambda: types.SimpleNamespace(
                        metastore_id="meta-123",
                        default_catalog_name=None,
                        catalog_name=None,
                        name=None,
                    ),
                    get=lambda _metastore_id: types.SimpleNamespace(
                        name=None,
                        default_catalog_name=None,
                        catalog_name=None,
                    ),
                )

        definition_json = {"Workspace": {"Acronym": "demo"}}

        with self.assertRaisesRegex(ValueError, "Unable to resolve Unity Catalog name"):
            self.databricks_utils.get_unity_catalog_targets(definition_json, FakeWorkspaceClient())

    def test_create_new_user_in_workspace_skips_missing_group(self) -> None:
        class FakeUsersAPI:
            def __init__(self):
                self.created = []

            def create(self, **kwargs):
                self.created.append(kwargs)
                return kwargs

        class FakeWorkspaceClient:
            def __init__(self):
                self.users = FakeUsersAPI()
                self.groups = types.SimpleNamespace(
                    list=lambda: [
                        types.SimpleNamespace(display_name="project_lead", id="lead-id"),
                        types.SimpleNamespace(display_name="project_users", id="users-id"),
                    ]
                )

        workspace_client = FakeWorkspaceClient()
        user = {"Email": "admin@example.com", "Role": "Admin", "ObjectId": "admin-id"}

        result = self.databricks_utils.create_new_user_in_workspace(workspace_client, user)

        self.assertIsNotNone(result)
        self.assertEqual("admin@example.com", result["user_name"])
        self.assertNotIn("groups", result)


class UnityCatalogAccountGroupsTests(unittest.TestCase):
    """Tests for syncing the <dbk-name>-lead/-user/-guest Unity Catalog account groups."""

    DBK_NAME = "gcqc-cto-fsdh-dbk-gta62-pre"

    setUp = DatabricksUtilsUnityCatalogTests.setUp
    tearDown = DatabricksUtilsUnityCatalogTests.tearDown
    _install_stub_modules = DatabricksUtilsUnityCatalogTests._install_stub_modules

    class FakeApiClient:
        def __init__(self, members_by_group):
            self.members_by_group = members_by_group
            self.patches = {}

        def do(self, method, path, body=None, **_kwargs):
            group_id = path.rsplit("/", 1)[-1]
            if method == "GET":
                return {"id": group_id, "members": self.members_by_group.get(group_id, [])}
            if method == "PATCH":
                self.patches[group_id] = body
                return None
            raise AssertionError(f"unexpected {method} {path}")

    def _workspace_client(self, groups, users, members_by_group=None):
        api_client = self.FakeApiClient(members_by_group or {})
        return types.SimpleNamespace(
            groups=types.SimpleNamespace(list=lambda: groups),
            users=types.SimpleNamespace(list=lambda: users),
            api_client=api_client,
        )

    def _account_groups(self):
        return [
            types.SimpleNamespace(display_name="admins", id="admins-id"),
            types.SimpleNamespace(display_name="project_lead", id="local-lead-id"),
            types.SimpleNamespace(display_name=f"{self.DBK_NAME}-lead", id="lead-id"),
            types.SimpleNamespace(display_name=f"{self.DBK_NAME}-user", id="user-id"),
            types.SimpleNamespace(display_name=f"{self.DBK_NAME}-guest", id="guest-id"),
            # another workspace's groups must be ignored
            types.SimpleNamespace(display_name="gcqc-cto-fsdh-dbk-gta621-pre-lead", id="other-lead-id"),
        ]

    @staticmethod
    def _user(user_id, email, object_id):
        return types.SimpleNamespace(id=user_id, user_name=email, emails=[], external_id=object_id)

    @staticmethod
    def _added(patch_body):
        return sorted(
            member["value"]
            for operation in patch_body["Operations"] if operation["op"] == "add"
            for member in operation["value"]["members"]
        )

    @staticmethod
    def _removed(patch_body):
        return sorted(
            operation["path"].split('"')[1]
            for operation in patch_body["Operations"] if operation["op"] == "remove"
        )

    def test_role_lookup_maps_owner_and_admin_to_lead(self) -> None:
        self.assertEqual(
            {"Owner": "lead", "Admin": "lead", "User": "user", "Guest": "guest"},
            self.databricks_utils.get_unity_catalog_account_group_lookup(),
        )

    def test_get_account_groups_finds_this_workspaces_groups_only(self) -> None:
        workspace_client = self._workspace_client(self._account_groups(), [])
        definition_json = {"Workspace": {"Acronym": "GTA62"}}

        groups = self.databricks_utils.get_unity_catalog_account_groups(definition_json, workspace_client)

        self.assertEqual({"lead": "lead-id", "user": "user-id", "guest": "guest-id"},
                         {suffix: group.id for suffix, group in groups.items()})

    def test_sync_adds_users_to_the_group_of_their_role(self) -> None:
        users = [
            self._user("u-owner", "owner@example.com", "oid-owner"),
            self._user("u-admin", "admin@example.com", "oid-admin"),
            self._user("u-user", "user@example.com", "oid-user"),
            self._user("u-guest", "guest@example.com", "oid-guest"),
        ]
        workspace_client = self._workspace_client(self._account_groups(), users)
        definition_json = {"Workspace": {"Acronym": "GTA62", "Users": [
            {"Email": "owner@example.com", "ObjectId": "oid-owner", "Role": "Owner"},
            {"Email": "admin@example.com", "ObjectId": "oid-admin", "Role": "Admin"},
            {"Email": "user@example.com", "ObjectId": "oid-user", "Role": "User"},
            {"Email": "guest@example.com", "ObjectId": "oid-guest", "Role": "Guest"},
        ]}}

        self.databricks_utils.synchronize_unity_catalog_account_groups(definition_json, workspace_client)

        patches = workspace_client.api_client.patches
        self.assertEqual({"lead-id", "user-id", "guest-id"}, set(patches))
        self.assertEqual(["u-admin", "u-owner"], self._added(patches["lead-id"]))
        self.assertEqual(["u-user"], self._added(patches["user-id"]))
        self.assertEqual(["u-guest"], self._added(patches["guest-id"]))
        self.assertEqual(
            ["urn:ietf:params:scim:api:messages:2.0:PatchOp"], patches["lead-id"]["schemas"]
        )

    def test_sync_moves_user_when_role_changes_and_leaves_unknown_members(self) -> None:
        users = [self._user("u-1", "promoted@example.com", "oid-1")]
        workspace_client = self._workspace_client(
            self._account_groups(),
            users,
            members_by_group={
                "guest-id": [{"value": "u-1", "display": "promoted@example.com"}],
                "lead-id": [{"value": "sp-terraform", "display": "terraform-sp"}],
            },
        )
        definition_json = {"Workspace": {"Acronym": "GTA62", "Users": [
            {"Email": "promoted@example.com", "ObjectId": "oid-1", "Role": "User"},
        ]}}

        self.databricks_utils.synchronize_unity_catalog_account_groups(definition_json, workspace_client)

        patches = workspace_client.api_client.patches
        self.assertEqual({"user-id", "guest-id"}, set(patches))
        self.assertEqual(["u-1"], self._added(patches["user-id"]))
        self.assertEqual(["u-1"], self._removed(patches["guest-id"]))
        self.assertEqual([], self._added(patches["guest-id"]))

    def test_sync_removes_removed_users_already_deleted_from_workspace(self) -> None:
        workspace_client = self._workspace_client(
            self._account_groups(),
            [],
            members_by_group={
                "user-id": [
                    {"value": "u-gone", "display": "Gone@Example.com"},
                    {"value": "u-other", "display": "other@example.com"},
                ],
            },
        )
        definition_json = {"Workspace": {"Acronym": "GTA62", "Users": [
            {"Email": "gone@example.com", "ObjectId": "oid-gone", "Role": "Removed"},
        ]}}

        self.databricks_utils.synchronize_unity_catalog_account_groups(definition_json, workspace_client)

        patches = workspace_client.api_client.patches
        self.assertEqual({"user-id"}, set(patches))
        self.assertEqual(["u-gone"], self._removed(patches["user-id"]))

    def test_sync_makes_no_changes_when_groups_are_up_to_date(self) -> None:
        users = [self._user("u-guest", "guest@example.com", "oid-guest")]
        workspace_client = self._workspace_client(
            self._account_groups(),
            users,
            members_by_group={"guest-id": [{"value": "u-guest", "display": "guest@example.com"}]},
        )
        definition_json = {"Workspace": {"Acronym": "GTA62", "Users": [
            {"Email": "guest@example.com", "ObjectId": "oid-guest", "Role": "Guest"},
        ]}}

        self.databricks_utils.synchronize_unity_catalog_account_groups(definition_json, workspace_client)

        self.assertEqual({}, workspace_client.api_client.patches)

    def test_sync_skips_workspaces_without_account_groups(self) -> None:
        groups = [types.SimpleNamespace(display_name="project_lead", id="local-lead-id")]
        workspace_client = self._workspace_client(
            groups, [self._user("u-1", "owner@example.com", "oid-1")]
        )
        definition_json = {"Workspace": {"Acronym": "GTA62", "Users": [
            {"Email": "owner@example.com", "ObjectId": "oid-1", "Role": "Owner"},
        ]}}

        self.databricks_utils.synchronize_unity_catalog_account_groups(definition_json, workspace_client)

        self.assertEqual({}, workspace_client.api_client.patches)


class WorkspaceRoleGroupsTests(unittest.TestCase):
    """Tests for putting users in the Databricks workspace group of their portal role."""

    setUp = DatabricksUtilsUnityCatalogTests.setUp
    tearDown = DatabricksUtilsUnityCatalogTests.tearDown
    _install_stub_modules = DatabricksUtilsUnityCatalogTests._install_stub_modules

    WORKSPACE_GROUPS_API_PATH = "/api/2.0/preview/scim/v2/Groups"

    class FakeApiClient:
        def __init__(self):
            self.patches = []

        def do(self, method, path, body=None, **_kwargs):
            if method != "PATCH":
                raise AssertionError(f"unexpected {method} {path}")
            self.patches.append((path, body))

    class FakeUsersAPI:
        def __init__(self):
            self.created = []

        def create(self, **kwargs):
            self.created.append(kwargs)
            return kwargs

        def update(self, **_kwargs):
            raise AssertionError("group membership must be changed on the groups, not with users.update")

    def _workspace_client(self, groups=None):
        return types.SimpleNamespace(
            groups=types.SimpleNamespace(list=lambda: groups if groups is not None else self._groups()),
            users=self.FakeUsersAPI(),
            api_client=self.FakeApiClient(),
        )

    @staticmethod
    def _groups():
        return [
            types.SimpleNamespace(display_name="admins", id="admins-id"),
            types.SimpleNamespace(display_name="project_lead", id="lead-id"),
            types.SimpleNamespace(display_name="project_users", id="users-id"),
            types.SimpleNamespace(display_name="project_guest", id="guest-id"),
            types.SimpleNamespace(display_name="users", id="all-users-id"),
            types.SimpleNamespace(display_name="gcqc-cto-fsdh-dbk-ndt-dev-lead", id="uc-lead-id"),
        ]

    @staticmethod
    def _workspace_user(*group_names_and_ids):
        groups = [types.SimpleNamespace(display=name, value=group_id) for name, group_id in group_names_and_ids]
        return types.SimpleNamespace(id="u-1", user_name="person@example.com", groups=groups or None)

    def _changes(self, workspace_client):
        """Returns the membership changes as (operation, group id) pairs, checking each PATCH request."""
        changes = []
        for path, body in workspace_client.api_client.patches:
            self.assertTrue(path.startswith(self.WORKSPACE_GROUPS_API_PATH + "/"), path)
            self.assertEqual(["urn:ietf:params:scim:api:messages:2.0:PatchOp"], body["schemas"])
            group_id = path.rsplit("/", 1)[-1]
            for operation in body["Operations"]:
                if operation["op"] == "add":
                    self.assertEqual([{"value": "u-1"}], operation["value"]["members"])
                else:
                    self.assertEqual('members[value eq "u-1"]', operation["path"])
                changes.append((operation["op"], group_id))
        return sorted(changes)

    def _set_group(self, workspace_client, workspace_user, role):
        self.databricks_utils.set_user_group_in_workspace(
            workspace_client, workspace_user, {"Email": "person@example.com", "Role": role}
        )

    def test_workspace_lead_is_moved_from_project_lead_to_admins(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user(("project_lead", "lead-id"), ("users", "all-users-id"))

        self._set_group(workspace_client, workspace_user, "Owner")

        self.assertEqual([("add", "admins-id"), ("remove", "lead-id")], self._changes(workspace_client))

    def test_guest_is_moved_from_project_users_to_project_guest(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user(("project_users", "users-id"))

        self._set_group(workspace_client, workspace_user, "Guest")

        self.assertEqual([("add", "guest-id"), ("remove", "users-id")], self._changes(workspace_client))

    def test_demoted_workspace_lead_is_removed_from_admins(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user(("admins", "admins-id"))

        self._set_group(workspace_client, workspace_user, "User")

        self.assertEqual([("add", "users-id"), ("remove", "admins-id")], self._changes(workspace_client))

    def test_user_without_groups_is_added_to_the_group_of_their_role(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user()

        self._set_group(workspace_client, workspace_user, "Owner")

        self.assertEqual([("add", "admins-id")], self._changes(workspace_client))

    def test_no_changes_when_user_is_already_in_the_group_of_their_role(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user(("admins", "admins-id"), ("users", "all-users-id"))

        self._set_group(workspace_client, workspace_user, "Admin")

        self.assertEqual([], self._changes(workspace_client))

    def test_other_groups_are_left_alone(self) -> None:
        workspace_client = self._workspace_client()
        workspace_user = self._workspace_user(
            ("project_guest", "guest-id"),
            ("users", "all-users-id"),
            ("gcqc-cto-fsdh-dbk-ndt-dev-lead", "uc-lead-id"),
        )

        self._set_group(workspace_client, workspace_user, "Guest")

        self.assertEqual([], self._changes(workspace_client))

    def test_groups_are_unchanged_when_the_role_group_does_not_exist(self) -> None:
        groups = [group for group in self._groups() if group.display_name != "project_guest"]
        workspace_client = self._workspace_client(groups)
        workspace_user = self._workspace_user(("project_users", "users-id"))

        self._set_group(workspace_client, workspace_user, "Guest")

        self.assertEqual([], self._changes(workspace_client))

    def test_new_workspace_lead_is_created_in_admins(self) -> None:
        workspace_client = self._workspace_client()

        self.databricks_utils.create_new_user_in_workspace(
            workspace_client, {"Email": "lead@example.com", "Role": "Owner", "ObjectId": "oid-lead"}
        )

        created = workspace_client.users.created[0]
        self.assertEqual(["admins-id"], [group.kwargs["value"] for group in created["groups"]])

    def test_new_guest_is_created_in_project_guest(self) -> None:
        workspace_client = self._workspace_client()

        self.databricks_utils.create_new_user_in_workspace(
            workspace_client, {"Email": "guest@example.com", "Role": "Guest", "ObjectId": "oid-guest"}
        )

        created = workspace_client.users.created[0]
        self.assertEqual(["guest-id"], [group.kwargs["value"] for group in created["groups"]])


if __name__ == "__main__":
    unittest.main()
