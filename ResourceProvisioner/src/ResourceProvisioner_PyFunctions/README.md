# Resource Provisioner Python Functions

## Prerequisites

Before running the functions locally, you need to install the Azure Functions Core Tools and Poetry.

On Windows, you can use `winget`:

```powershell
winget install Python.Python.3.12
winget install Python.Poetry
winget install Microsoft.Azure.FunctionsCoreTools
```

On Linux, install the prerequisites and Azure Functions Core Tools with the package manager:

```bash
curl https://packages.microsoft.com/keys/microsoft.asc | gpg --dearmor > microsoft.gpg
sudo install -o root -g root -m 644 microsoft.gpg /etc/apt/trusted.gpg.d/
sudo sh -c 'echo "deb [arch=amd64] https://packages.microsoft.com/repos/azure-cli/ $(lsb_release -cs) main" > /etc/apt/sources.list.d/azure-cli.list'
sudo apt-get update
sudo apt-get install -y azure-functions-core-tools-4
```

If `poetry` is not already installed on Linux, install it with:

```bash
curl -sSL https://install.python-poetry.org | python3 -
```

Install the project dependencies with Poetry:

```powershell
poetry install
```

## Running Python tests

The project’s tests are written with Python’s built-in `unittest` framework and can be run from the project root.

```bash
poetry run python -m unittest discover -s tests -v
```

To run a single test module:

```bash
poetry run python -m unittest tests.test_function_app -v
```

If you prefer to run the suite with `pytest`, the tests should still work because they use standard `unittest` classes, but the repo does not require `pytest` for normal local validation.

Install Azure Functions Core Tools separately if the `func` command is not available:

```powershell
winget install Microsoft.Azure.FunctionsCoreTools
```

To run the function app locally, start the host from the project directory:

```powershell
func start --python
```

> Note: `poetry run` is only for Python packages in the Poetry environment. The `func` command comes from Azure Functions Core Tools and must be installed independently.

## Overview

This project contains the Python functions for the Resource Provisioner. The functions are deployed to Azure Functions and are triggered by events from the Storage Queue.

In order for the functions to run, the following configuration variables must be set in your `local.settings.json`

```json
{
  "IsEncrypted": false,
  "Values": {
    "FUNCTIONS_WORKER_RUNTIME": "python",
    "AzureWebJobsAzureStorageQueueConnectionString": "<azurite_storage_connection_string>",
    "AzureWebJobsStorage": "UseDevelopmentStorage=true"
  }
}
```

Or you can run the following commands to set the environment variables:

```pwsh
$env:AzureClientId = (az keyvault secret show --name "devops-client-id" --vault-name "fsdh-key-dev" --query value -o tsv)
$env:AzureClientSecret = (az keyvault secret show --name "devops-client-secret" --vault-name "fsdh-key-dev" --query value -o tsv)
$env:AzureTenantId = "8c1a4d93-d828-4d0e-9303-fd3bd611c822"
```

To launch the functions locally, you can use the following command:

```pwsh
func start --python
```

> Note: The functions will not run locally without the required environment variables set and azurite running.

## SynchronizeWorkspaceUsersHttpTrigger

This function is triggered by a message in the Storage Queue. The message contains the workspace definition file with the list of users and their roles. The function will synchronize the users and their roles with the workspace.

## Databricks Workspace Group Mapping

Each workspace user is put in the Databricks workspace group of their portal role (`get_definition_role_lookup` in [lib/databricks_utils.py](lib/databricks_utils.py)) and removed from the other role groups, so a role change also moves the user out of their old group. The groups and their permissions come from the `azure-databricks` Terraform module.

| Portal role | Databricks workspace group |
|---|---|
| Workspace Lead (`Owner`) | `admins` |
| Admin | `admins` |
| Collaborator (`User`) | `project_users` |
| Guest | `project_guest` |

Workspace Leads used to be put in `project_lead`; the sync removes them from it. Other groups, such as the Unity Catalog account groups, aren't changed by this step.

## Unity Catalog Permission Mapping

Unity Catalog role presets and permission constants are defined in [lib/unity_catalog_constants.py](lib/unity_catalog_constants.py).

The role-to-permission matrix is documented in [UNITY_CATALOG_ROLE_PERMISSION_MATRIX.md](UNITY_CATALOG_ROLE_PERMISSION_MATRIX.md).

Current preset behavior:

- Owner: `ALL_PRIVILEGES`
- Guest (`DATA_READER`): `USE_CATALOG`, `BROWSE`, `USE_SCHEMA`, `EXECUTE`, `READ_VOLUME`, `SELECT`
- Admin/User (`DATA_EDITOR`): `USE_CATALOG`, `CREATE_SCHEMA`, `BROWSE`, `APPLY_TAG`, `USE_SCHEMA`, `EXECUTE`, `READ_VOLUME`, `SELECT`, `MODIFY`, `WRITE_VOLUME`, `CREATE_FUNCTION`, `CREATE_MATERIALIZED_VIEW`, `CREATE_MODEL`, `CREATE_TABLE`, `CREATE_VOLUME`

Notes:

- Permission tokens use Databricks API/SQL GRANT privilege names.
- Workspace synchronization applies a single merged preset privilege list to the catalog grant.
- Grant failures are raised so the workspace sync is reported as failed instead of successful.


```mermaid
flowchart
    Start --> Clean["`
    **remove_deleted_users_in_workspace**
    *Clean the users in the workspace. Any users without an external ID in the databricks workspace will be removed as they no longer exist in MS Graph.*
    `"]

    Clean --> Sync["`
    **synchronize_workspace_users**
    *Synchronizes the workspace users with the users defined in the definition file.*
    `"]
    Sync -->|for each user in definition| Exists["`
    Check user is in workspace.
    *if user['ObjectId'] == workspace_user.external_id:*
    `"]
    
    Exists-->|user exists| SetGroup["`
    **set_user_group_in_workspace**
    *Add the user to the group of their role and remove them from the other role groups.*
    `"]
    Exists-->|user doesn't exist| Add["`
    **create_new_user_in_workspace**
    *Create a new user in the workspace with the correct group assignment.*
    `"]

    SetGroup --> Empty["`*Synchronize the Databricks workspace for removed users.*`"]
    Add --> Empty

    Empty --> |for each user in workspace| CheckDef["`
    Check user is in definition file.
    *if workspace_user.external_id not in definition_users_object_ids:*
    `"]

    CheckDef -->|user not in definition| Remove["`
    **remove_user_from_workspace**
    *Remove the user from the workspace as they are not in the definition file.*
    `"]

    CheckDef -->|user in definition| End
    Remove --> End
```

## Docker build

### Building docker image

```bash
docker build --tag fsdh-pyfunction:latest .
```

### Running docker image

```bash
docker run -p 8080:80 \
-e AzureClientId=$AzureClientId \
-e AzureClientId=$AzureClientId \
-e AzureClientSecret=$AzureClientSecret \
-e AzureTenantId=$AzureTenantId \
-e AzureSubscriptionId=$AzureSubscriptionId \
-e DatahubServiceBus=$DatahubServiceBus \
-e Datahub_ENVNAME=$Datahub_ENVNAME \
 fsdh-pyfunction:latest
```

```bash
docker run -p 8080:80 -e AzureClientId=$env:AzureClientId -e AzureClientId=$env:AzureClientId -e AzureClientSecret=$env:AzureClientSecret -e AzureTenantId=$env:AzureTenantId -e AzureSubscriptionId=$env:AzureSubscriptionId -e DatahubServiceBus=$env:DatahubServiceBus -e Datahub_ENVNAME=$env:Datahub_ENVNAME fsdh-pyfunction:latest
 ```

### Running docker image from ACR

```bash
docker pull fsdhacrdev.azurecr.io/fsdh/user-py:latest
```

```bash
docker run -p 8080:80 -e AzureClientId=$AzureClientId -e AzureClientId=$AzureClientId -e AzureClientSecret=$AzureClientSecret -e AzureTenantId=$AzureTenantId -e AzureSubscriptionId=$AzureSubscriptionId -e DatahubServiceBus=$DatahubServiceBus -e Datahub_ENVNAME=$Datahub_ENVNAME  fsdhacrdev.azurecr.io/fsdh/user-py:latest
```

