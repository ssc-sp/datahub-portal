using System.Collections.Generic;
using System.Text.Json;
using Datahub.Core.Model.Projects;
using Datahub.Core.Utils;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;
using Xunit;

namespace Datahub.Tests;

public class WebAppContainerTests
{
    [Theory]
    [InlineData("nginx")]
    [InlineData("nginx:1.27")]
    [InlineData("library/nginx:latest")]
    [InlineData("ghcr.io/my-org/my-app:latest")]
    [InlineData("ghcr.io/my-org/my_app-2/web:v1.2.3")]
    [InlineData("myregistry.azurecr.io/team/app:2026-12-08")]
    [InlineData("localhost:5000/app")]
    [InlineData("ghcr.io/my-org/my-app@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef")]
    public void IsValidImage_AcceptsImageReferences(string image)
    {
        Assert.True(WebAppContainer.IsValidImage(image));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("https://ghcr.io/my-org/my-app:latest")]
    [InlineData("ghcr.io/my-org/my app:latest")]
    [InlineData("ghcr.io/My-Org/my-app:latest")]
    [InlineData("ghcr.io/my-org/my-app:")]
    [InlineData("https://github.com/my-org/my-app.git")]
    [InlineData("docker-compose.yml path/to/compose.yaml")]
    public void IsValidImage_RejectsOtherValues(string? image)
    {
        Assert.False(WebAppContainer.IsValidImage(image));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(80, true)]
    [InlineData(3838, true)]
    [InlineData(65535, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(65536, false)]
    public void IsValidPort_ChecksRange(int port, bool expected)
    {
        Assert.Equal(expected, WebAppContainer.IsValidPort(port));
    }

    [Theory]
    [InlineData("nginx:1.27", "https://index.docker.io")]
    [InlineData("library/nginx", "https://index.docker.io")]
    [InlineData("my-org/my-app:latest", "https://index.docker.io")]
    [InlineData("ghcr.io/my-org/my-app:latest", "https://ghcr.io")]
    [InlineData("myregistry.azurecr.io/app", "https://myregistry.azurecr.io")]
    [InlineData("localhost:5000/app", "https://localhost:5000")]
    [InlineData("localhost/app", "https://localhost")]
    public void GetRegistryUrl_ReturnsTheImageRegistry(string image, string expected)
    {
        Assert.Equal(expected, WebAppContainer.GetRegistryUrl(image));
    }

    [Fact]
    public void GetLinuxFxVersion_RunsTheImageAsASingleContainer()
    {
        Assert.Equal("DOCKER|ghcr.io/my-org/my-app:latest", WebAppContainer.GetLinuxFxVersion("ghcr.io/my-org/my-app:latest"));
    }

    [Fact]
    public void ExtractAppServiceConfiguration_ReadsImageAndPort()
    {
        var config = TerraformVariableExtraction.ExtractAppServiceConfiguration(Resource(new()
        {
            [TerraformVariableExtraction.AppServiceContainerImageKey] = "ghcr.io/my-org/my-app:latest",
            [TerraformVariableExtraction.AppServiceContainerPortKey] = "3838"
        }));

        Assert.Equal("ghcr.io/my-org/my-app:latest", config.ContainerImage);
        Assert.Equal(3838, config.ContainerPort);
        Assert.False(config.IsLegacyComposeConfiguration);
        Assert.True(config.IsConfigured);
        Assert.Equal("app-id", config.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-port")]
    [InlineData("0")]
    [InlineData("70000")]
    public void ExtractAppServiceConfiguration_DefaultsThePortTo80(string? port)
    {
        var inputJson = new Dictionary<string, string>
        {
            [TerraformVariableExtraction.AppServiceContainerImageKey] = "nginx"
        };
        if (port is not null)
        {
            inputJson[TerraformVariableExtraction.AppServiceContainerPortKey] = port;
        }

        var config = TerraformVariableExtraction.ExtractAppServiceConfiguration(Resource(inputJson));

        Assert.Equal(WebAppContainer.DefaultPort, config.ContainerPort);
    }

    [Fact]
    public void ExtractAppServiceConfiguration_FlagsAnOlderComposeConfiguration()
    {
        var config = TerraformVariableExtraction.ExtractAppServiceConfiguration(Resource(new()
        {
            ["app_service_framework"] = "Docker compose",
            ["app_service_git_repo"] = "https://github.com/my-org/my-app.git",
            [TerraformVariableExtraction.AppServiceLegacyComposePathKey] = "docker-compose.yml"
        }));

        Assert.Equal(string.Empty, config.ContainerImage);
        Assert.True(config.IsLegacyComposeConfiguration);
        Assert.True(config.IsConfigured);
    }

    [Fact]
    public void ExtractAppServiceConfiguration_IsNotConfiguredWithoutImageOrCompose()
    {
        var config = TerraformVariableExtraction.ExtractAppServiceConfiguration(Resource(new()));

        Assert.False(config.IsLegacyComposeConfiguration);
        Assert.False(config.IsConfigured);
    }

    [Fact]
    public void AppServiceConfiguration_StillSerializesTheFieldsOlderResourceProvisionersRequire()
    {
        // Resource Provisioner versions before bug 5284 reject a workspace definition without these fields.
        var json = JsonSerializer.Serialize(new AppServiceConfiguration { ContainerImage = "nginx:1.27" });

        using var document = JsonDocument.Parse(json);
        foreach (var required in new[] { "Framework", "GitRepo", "ComposePath" })
        {
            Assert.True(document.RootElement.TryGetProperty(required, out var value), required);
            Assert.Equal(JsonValueKind.String, value.ValueKind);
        }
    }

    private static Project_Resources2 Resource(Dictionary<string, string> inputJson) => new()
    {
        ResourceType = "terraform:azure-app-service",
        InputJsonContent = JsonSerializer.Serialize(inputJson),
        JsonContent = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["app_service_id"] = "app-id",
            ["app_service_host_name"] = "app.example"
        })
    };
}
