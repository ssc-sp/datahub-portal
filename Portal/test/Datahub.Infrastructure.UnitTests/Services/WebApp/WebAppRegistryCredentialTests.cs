using System.Text.Json;
using Datahub.Core.Model.Projects;
using Datahub.Core.Utils;
using Datahub.Infrastructure.Services.WebApp;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;
using FluentAssertions;

namespace Datahub.Infrastructure.UnitTests.Services.WebApp;

[TestFixture]
public class WebAppRegistryCredentialTests
{
    private const string Username = WebAppContainer.RegistryUsernameAppSetting;
    private const string Password = WebAppContainer.RegistryPasswordAppSetting;

    [Test]
    public void ApplyRegistryCredentialKeys_AddsCredentialsForAPrivateImageAndKeepsOtherVariables()
    {
        var inputJson = new Dictionary<string, string>
        {
            [TerraformVariableExtraction.EnvironmentVariableKeysKey] = JsonSerializer.Serialize(new[] { "MY_SETTING" })
        };

        var result = WorkspaceWebAppManagementService.ApplyRegistryCredentialKeys(inputJson, isPrivateImage: true);

        Keys(result).Should().Equal("MY_SETTING", Username, Password);
    }

    [Test]
    public void ApplyRegistryCredentialKeys_DoesNotDuplicateSavedCredentials()
    {
        var inputJson = new Dictionary<string, string>
        {
            [TerraformVariableExtraction.EnvironmentVariableKeysKey] = JsonSerializer.Serialize(new[] { Username, Password })
        };

        var result = WorkspaceWebAppManagementService.ApplyRegistryCredentialKeys(inputJson, isPrivateImage: true);

        Keys(result).Should().Equal(Username, Password);
    }

    [Test]
    public void ApplyRegistryCredentialKeys_RemovesCredentialsForAPublicImage()
    {
        var inputJson = new Dictionary<string, string>
        {
            [TerraformVariableExtraction.EnvironmentVariableKeysKey] = JsonSerializer.Serialize(new[] { Username, "MY_SETTING", Password })
        };

        var result = WorkspaceWebAppManagementService.ApplyRegistryCredentialKeys(inputJson, isPrivateImage: false);

        Keys(result).Should().Equal("MY_SETTING");
    }

    [Test]
    public void ApplyRegistryCredentialKeys_LeavesAPublicImageWithoutVariablesUnchanged()
    {
        var inputJson = new Dictionary<string, string> { ["template_name"] = "azure-app-service" };

        var result = WorkspaceWebAppManagementService.ApplyRegistryCredentialKeys(inputJson, isPrivateImage: false);

        result.Should().BeEquivalentTo(new Dictionary<string, string> { ["template_name"] = "azure-app-service" });
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ExtractAppServiceConfiguration_IsPrivateWhenTheRegistryPasswordIsAnEnvironmentVariable(bool hasPassword)
    {
        var keys = hasPassword ? new[] { Username, Password } : new[] { "MY_SETTING" };
        var resource = new Project_Resources2
        {
            InputJsonContent = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                [TerraformVariableExtraction.AppServiceContainerImageKey] = "ghcr.io/my-org/app:latest",
                [TerraformVariableExtraction.EnvironmentVariableKeysKey] = JsonSerializer.Serialize(keys)
            }),
            JsonContent = "{}"
        };

        TerraformVariableExtraction.ExtractAppServiceConfiguration(resource).IsPrivateImage.Should().Be(hasPassword);
    }

    [Test]
    public void AppServiceConfiguration_DoesNotSerializeRegistryCredentials()
    {
        // The configuration is part of the workspace definition sent to the Resource Provisioner.
        var json = JsonSerializer.Serialize(new AppServiceConfiguration
        {
            ContainerImage = "ghcr.io/my-org/app:latest",
            IsPrivateImage = true,
            RegistryUsername = "my-user",
            RegistryPassword = "my-token"
        });

        json.Should().NotContain("my-user").And.NotContain("my-token")
            .And.NotContain(nameof(AppServiceConfiguration.IsPrivateImage));
    }

    private static List<string> Keys(Dictionary<string, string> inputJson) =>
        JsonSerializer.Deserialize<List<string>>(inputJson[TerraformVariableExtraction.EnvironmentVariableKeysKey])!;
}
