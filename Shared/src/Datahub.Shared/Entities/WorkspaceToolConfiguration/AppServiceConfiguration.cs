using System.Text.Json.Serialization;

namespace Datahub.Shared.Entities.WorkspaceToolConfiguration
{
    public class AppServiceConfigurationEnhanced : AppServiceConfiguration
    {
        public override IWorkspaceToolConfiguration ReadFromWorkspaceDefinition(WorkspaceDefinition workspaceDefinition) =>
            workspaceDefinition.AppData.AppServiceConfiguration ?? new AppServiceConfigurationEnhanced();
    }

    public class AppServiceConfiguration : IWorkspaceToolConfiguration, IWorkspaceToolWithSuffix
    {
        /// <summary>
        /// Gets or sets the container image the web app runs, for example <c>ghcr.io/org/app:latest</c>.
        /// </summary>
        public string ContainerImage { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the port the container listens on. App Service sends traffic to it (WEBSITES_PORT).
        /// </summary>
        public int ContainerPort { get; set; } = WebAppContainer.DefaultPort;

        /// <summary>
        /// Gets or sets a value indicating whether the saved configuration is an older Docker Compose configuration with no container image.
        /// Such a web app keeps running, but it must be configured again before it can be redeployed.
        /// </summary>
        public bool IsLegacyComposeConfiguration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the image is in a private registry. The registry credentials are
        /// kept as the workspace environment variables DOCKER_REGISTRY_SERVER_USERNAME and DOCKER_REGISTRY_SERVER_PASSWORD.
        /// </summary>
        [JsonIgnore]
        public bool IsPrivateImage { get; set; }

        /// <summary>
        /// Gets or sets a new registry username entered in the configuration form. Empty keeps the saved value.
        /// Never saved in the workspace definition.
        /// </summary>
        [JsonIgnore]
        public string? RegistryUsername { get; set; }

        /// <summary>
        /// Gets or sets a new registry password or access token entered in the configuration form. Empty keeps the saved value.
        /// Never saved in the workspace definition.
        /// </summary>
        [JsonIgnore]
        public string? RegistryPassword { get; set; }

        // Docker Compose settings, no longer used. They stay so that the workspace definition still carries them:
        // Resource Provisioner versions before bug 5284 require Framework, GitRepo and ComposePath when they read it.
        // Remove them once every environment runs a Resource Provisioner with this class.
        public string Framework { get; set; } = string.Empty;
        public string GitRepo { get; set; } = string.Empty;
        public bool IsGitRepoPrivate { get; set; }
        public string GitTokenSecretName { get; set; } = "app-service-git-token";
        public string? GitToken { get; set; }
        public string ComposePath { get; set; } = string.Empty;

        public string? Id { get; set; }
        public string? HostName { get; set; }
        public string? ResourceNameSuffix { get; set; }

        /// <summary>
        /// Gets or sets the full Azure resource ID of the subnet used for VNet integration.
        /// Not set by the portal: Protected B App Services use the App Service subnet of the workspace's subnet group.
        /// Example: /subscriptions/{subId}/resourceGroups/{rg}/providers/Microsoft.Network/virtualNetworks/{vnet}/subnets/{name}
        /// </summary>
        public string? SubnetId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the web app has a configuration, either a container image or an older Docker Compose configuration.
        /// </summary>
        public bool IsConfigured => !string.IsNullOrWhiteSpace(ContainerImage) || IsLegacyComposeConfiguration;

        public IWorkspaceToolConfiguration Clone()
        {
            return new AppServiceConfiguration
            {
                ContainerImage = ContainerImage,
                ContainerPort = ContainerPort,
                IsLegacyComposeConfiguration = IsLegacyComposeConfiguration,
                IsPrivateImage = IsPrivateImage,
                RegistryUsername = RegistryUsername,
                RegistryPassword = RegistryPassword,
                Id = Id,
                HostName = HostName,
                ResourceNameSuffix = ResourceNameSuffix,
                SubnetId = SubnetId
            };
        }

        public void WriteToWorkspaceDefinition(WorkspaceDefinition workspaceDefinition)
        {
            workspaceDefinition.AppData.AppServiceConfiguration = this;
        }

        public virtual IWorkspaceToolConfiguration ReadFromWorkspaceDefinition(WorkspaceDefinition workspaceDefinition) =>
            workspaceDefinition.AppData.AppServiceConfiguration ?? new AppServiceConfiguration();

        public virtual string GetPropertyLabel(string propertyName)
        {
            return propertyName switch
            {
                _ => propertyName
            };
        }

        public string GenerateResourceInputJson()
        {
            return "{}";
        }
    }

    public static class AppServiceTemplates
    {
        public const string CUSTOM = "Docker compose";
    }
}
