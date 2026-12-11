using Datahub.Core.Utils;
using Datahub.Infrastructure.Services.WebApp;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;
using FluentAssertions;

namespace Datahub.Infrastructure.UnitTests.Services.WebApp;

[TestFixture]
public class WorkspaceWebAppContainerConfigurationTests
{
    [Test]
    public void ApplyContainerConfiguration_SavesImageAndPortAndRemovesComposeKeys()
    {
        var inputJson = new Dictionary<string, string>
        {
            ["template_name"] = "azure-app-service",
            ["app_service_framework"] = "Docker compose",
            ["app_service_git_repo"] = "https://github.com/my-org/my-app.git",
            ["app_service_git_repo_visibility"] = "False",
            ["app_service_git_token_secret_name"] = "app-service-git-token",
            ["app_service_compose_path"] = "docker-compose.yml"
        };

        var result = WorkspaceWebAppManagementService.ApplyContainerConfiguration(inputJson, new AppServiceConfiguration
        {
            ContainerImage = "  ghcr.io/my-org/my-app:latest ",
            ContainerPort = 3838
        });

        result.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["template_name"] = "azure-app-service",
            [TerraformVariableExtraction.AppServiceContainerImageKey] = "ghcr.io/my-org/my-app:latest",
            [TerraformVariableExtraction.AppServiceContainerPortKey] = "3838"
        });
    }

    [Test]
    public void ApplyContainerConfiguration_StartsFromEmptyInput()
    {
        var result = WorkspaceWebAppManagementService.ApplyContainerConfiguration(null, new AppServiceConfiguration
        {
            ContainerImage = "nginx:1.27"
        });

        result.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            [TerraformVariableExtraction.AppServiceContainerImageKey] = "nginx:1.27",
            [TerraformVariableExtraction.AppServiceContainerPortKey] = "80"
        });
    }
}
