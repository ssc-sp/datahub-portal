using Datahub.Core.Utils;
using Datahub.Infrastructure.Services.WebApp;
using FluentAssertions;

namespace Datahub.Infrastructure.UnitTests.Services.WebApp;

[TestFixture]
public class WebAppEnvironmentVariableReferenceTests
{
    [TestCase("MY_KEY", "my-key")]
    [TestCase("DOCKER_REGISTRY_SERVER_PASSWORD", "docker-registry-server-password")]
    [TestCase("Mixed_Case_Key", "mixed-case-key")]
    [TestCase("NOUNDERSCORE", "nounderscore")]
    public void ToEnvironmentVariableSecretName_UsesKeyVaultSecretNameRules(string key, string expected)
    {
        TerraformVariableExtraction.ToEnvironmentVariableSecretName(key).Should().Be(expected);
    }

    [Test]
    public void BuildEnvironmentVariableReference_PointsToTheSecretTheTableSaves()
    {
        // The environment variables table stores DOCKER_REGISTRY_SERVER_PASSWORD as docker-registry-server-password.
        // A reference to the raw key has invalid syntax (Key Vault secret names can't contain underscores)
        // and the web app would get the reference text instead of the value.
        var reference = WorkspaceWebAppManagementService.BuildEnvironmentVariableReference(
            "fsdh-proj-test-dev-kv", "DOCKER_REGISTRY_SERVER_PASSWORD");

        reference.Should().Be(
            "@Microsoft.KeyVault(VaultName=fsdh-proj-test-dev-kv;SecretName=docker-registry-server-password)");
    }
}
