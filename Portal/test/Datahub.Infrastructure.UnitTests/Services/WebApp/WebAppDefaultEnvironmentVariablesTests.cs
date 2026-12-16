using System.Text.Json;
using Datahub.Application.Services.WebApp;
using Datahub.Core.Model.Projects;
using Datahub.Infrastructure.Services.WebApp;
using Datahub.Shared;
using Datahub.Shared.Entities;
using FluentAssertions;
using Vars = Datahub.Infrastructure.Services.WebApp.WebAppDefaultEnvironmentVariables;

namespace Datahub.Infrastructure.UnitTests.Services.WebApp;

[TestFixture]
public class WebAppDefaultEnvironmentVariablesTests
{
    private const string Acronym = "ABC1";
    private const string KeyVault = "fsdh-proj-abc1-dev-kv";
    private const string AppUrl = "https://portal.example/app/ABC1/";
    private const string Host = "fsdh-abc1-psql-dev.postgres.database.azure.com";

    private static readonly PostgresConnection Postgres =
        new(Host, "fsdh", "datahub-psql-admin", "datahub-psql-password");

    private static Datahub_Project Workspace(params Project_Resources2[] resources) => new()
    {
        Project_Acronym_CD = Acronym,
        Resources = resources.ToList()
    };

    private static Project_Resources2 PostgresResource(string? status = TerraformStatus.Completed,
        string? serviceType = null, Dictionary<string, string>? json = null) => new()
    {
        ResourceType = serviceType ?? TerraformTemplate.AzurePostgresServiceTypes[0],
        Status = status,
        JsonContent = JsonSerializer.Serialize(json ?? new Dictionary<string, string>
        {
            ["postgres_dns"] = Host,
            ["postgres_db_name"] = "fsdh",
            ["postgres_secret_name_admin"] = "datahub-psql-admin",
            ["postgres_secret_name_password"] = "datahub-psql-password"
        })
    };

    [Test]
    public void Build_AlwaysSetsTheWorkspaceAndAppPath()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, false, null, []);

        variables[Vars.WorkspaceKey].Should().Be(Acronym);
        variables[Vars.AppPathKey].Should().Be(AppUrl);
    }

    [Test]
    public void Build_WithoutAnAppUrl_LeavesTheAppPathAlone()
    {
        var variables = Vars.Build(Acronym, null, KeyVault, false, null, []);

        variables.Should().NotContainKey(Vars.AppPathKey);
    }

    [Test]
    public void Build_WhenSyncedWithADatabase_SetsTheConnectionWithKeyVaultReferencesForTheCredentials()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, true, Postgres, []);

        variables[Vars.PostgresHostKey].Should().Be(Host);
        variables[Vars.PostgresPortKey].Should().Be("5432");
        variables[Vars.PostgresDatabaseKey].Should().Be("fsdh");
        variables[Vars.PostgresUserKey].Should().Be(
            "@Microsoft.KeyVault(VaultName=fsdh-proj-abc1-dev-kv;SecretName=datahub-psql-admin)");
        variables[Vars.PostgresPasswordKey].Should().Be(
            "@Microsoft.KeyVault(VaultName=fsdh-proj-abc1-dev-kv;SecretName=datahub-psql-password)");
    }

    [Test]
    public void Build_WhenNotSynced_RemovesTheDatabaseVariables()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, false, Postgres, []);

        foreach (var key in Vars.DatabaseKeys)
        {
            variables.Should().ContainKey(key).WhoseValue.Should().BeNull();
        }
    }

    [Test]
    public void Build_WhenSyncedButTheDatabaseIsGone_RemovesTheDatabaseVariables()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, true, null, []);

        foreach (var key in Vars.DatabaseKeys)
        {
            variables.Should().ContainKey(key).WhoseValue.Should().BeNull();
        }
    }

    [Test]
    public void Build_NeverChangesTheUsersOwnVariables()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, true, Postgres, ["PGHOST", "FSDH_WORKSPACE"]);

        variables.Should().NotContainKey("PGHOST");
        variables.Should().NotContainKey("FSDH_WORKSPACE");
        variables.Should().ContainKey(Vars.PostgresUserKey);
    }

    [Test]
    public void Build_WithAMissingSecretName_RemovesThatVariableInsteadOfPointingAtNothing()
    {
        var variables = Vars.Build(Acronym, AppUrl, KeyVault, true, Postgres with { PasswordSecretName = null }, []);

        variables[Vars.PostgresPasswordKey].Should().BeNull();
        variables[Vars.PostgresUserKey].Should().NotBeNull();
    }

    [Test]
    public void Describe_ListsTheVariablesInOrder_WithSecretNamesInsteadOfValues()
    {
        var variables = Vars.Describe(Acronym, AppUrl, true, Postgres);

        variables.Should().Equal(
            new WebAppDefaultEnvironmentVariable(Vars.WorkspaceKey, Acronym),
            new WebAppDefaultEnvironmentVariable(Vars.AppPathKey, AppUrl),
            new WebAppDefaultEnvironmentVariable(Vars.PostgresHostKey, Host),
            new WebAppDefaultEnvironmentVariable(Vars.PostgresPortKey, "5432"),
            new WebAppDefaultEnvironmentVariable(Vars.PostgresDatabaseKey, "fsdh"),
            new WebAppDefaultEnvironmentVariable(Vars.PostgresUserKey, null, "datahub-psql-admin"),
            new WebAppDefaultEnvironmentVariable(Vars.PostgresPasswordKey, null, "datahub-psql-password"));
    }

    [Test]
    public void Describe_WhenNotSyncedOrWithoutADatabase_ListsOnlyTheWorkspaceVariables()
    {
        var expected = new[] { Vars.WorkspaceKey, Vars.AppPathKey };

        Vars.Describe(Acronym, AppUrl, false, Postgres).Select(v => v.Key).Should().Equal(expected);
        Vars.Describe(Acronym, AppUrl, true, null).Select(v => v.Key).Should().Equal(expected);
    }

    [Test]
    public void Describe_KeepsTheUsersOwnKeys_WhichOnlyBuildLeavesOut()
    {
        Vars.Describe(Acronym, AppUrl, true, Postgres).Should().Contain(v => v.Key == Vars.PostgresHostKey);
        Vars.Build(Acronym, AppUrl, KeyVault, true, Postgres, [Vars.PostgresHostKey]).Should().NotContainKey(Vars.PostgresHostKey);
    }

    [Test]
    public void Describe_WithoutAnAppUrl_LeavesTheAppPathOut()
    {
        Vars.Describe(Acronym, null, false, null).Select(v => v.Key).Should().Equal(Vars.WorkspaceKey);
    }

    [Test]
    public void Apply_SetsValuesAndRemovesNulls_AndKeepsOtherSettings()
    {
        var appSettings = new Dictionary<string, string>
        {
            ["WEBSITES_PORT"] = "80",
            ["PGHOST"] = "old-host",
            ["PGPASSWORD"] = "old"
        };

        Vars.Apply(appSettings, new Dictionary<string, string?>
        {
            ["PGHOST"] = "new-host",
            ["PGPASSWORD"] = null,
            ["FSDH_WORKSPACE"] = Acronym
        });

        appSettings.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["WEBSITES_PORT"] = "80",
            ["PGHOST"] = "new-host",
            ["FSDH_WORKSPACE"] = Acronym
        });
    }

    [Test]
    public void GetPostgresConnection_ReadsTheDatabaseResource()
    {
        var connection = Vars.GetPostgresConnection(Workspace(PostgresResource()));

        connection.Should().Be(Postgres);
    }

    [Test]
    public void GetPostgresConnection_WorksForProtectedBDatabases()
    {
        var connection = Vars.GetPostgresConnection(
            Workspace(PostgresResource(serviceType: TerraformTemplate.AzurePostgresServiceTypes[1])));

        connection.Should().NotBeNull();
    }

    [TestCase(TerraformStatus.DeleteRequested)]
    [TestCase(TerraformStatus.DeleteInProgress)]
    [TestCase(TerraformStatus.Deleted)]
    public void GetPostgresConnection_IgnoresADeletedDatabase(string status)
    {
        Vars.GetPostgresConnection(Workspace(PostgresResource(status))).Should().BeNull();
    }

    [Test]
    public void GetPostgresConnection_IgnoresADatabaseWithoutAServerNameYet()
    {
        var resource = PostgresResource(TerraformStatus.InProgress, json: new Dictionary<string, string>());

        Vars.GetPostgresConnection(Workspace(resource)).Should().BeNull();
    }

    [Test]
    public void GetPostgresConnection_WithoutADatabase_ReturnsNull()
    {
        Vars.GetPostgresConnection(Workspace()).Should().BeNull();
        Vars.GetPostgresConnection(null).Should().BeNull();
    }

    [TestCase("true", true)]
    [TestCase("True", true)]
    [TestCase("false", false)]
    [TestCase("yes", false)]
    public void IsDatabaseVariablesEnabled_ReadsTheFlag(string value, bool expected)
    {
        Vars.IsDatabaseVariablesEnabled(new Dictionary<string, string> { [Vars.DatabaseVariablesEnabledKey] = value })
            .Should().Be(expected);
    }

    [Test]
    public void IsDatabaseVariablesEnabled_IsOffByDefault()
    {
        Vars.IsDatabaseVariablesEnabled(new Dictionary<string, string>()).Should().BeFalse();
        Vars.IsDatabaseVariablesEnabled(null).Should().BeFalse();
    }

    [Test]
    public void ReadInputJson_KeepsNonStringValuesAsJsonText()
    {
        var resource = new Project_Resources2
        {
            InputJsonContent = """{"environment_variables_keys":"[\"A\"]","count":3,"flag":true}"""
        };

        var json = WorkspaceWebAppManagementService.ReadInputJson(resource);

        json["environment_variables_keys"].Should().Be("[\"A\"]");
        json["count"].Should().Be("3");
        json["flag"].Should().Be("true");
    }
}
