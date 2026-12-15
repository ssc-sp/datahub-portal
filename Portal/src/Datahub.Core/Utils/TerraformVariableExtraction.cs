#nullable enable

using System.Text.Json;
using Datahub.Core.Model.Projects;
using Datahub.Shared;
using Datahub.Shared.Entities;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;

namespace Datahub.Core.Utils;

/// <summary>
/// Provides methods to extract information from a Terraform project.
/// </summary>
public static class TerraformVariableExtraction
{
    /// <summary>Web app resource input JSON key for the container image.</summary>
    public const string AppServiceContainerImageKey = "app_service_container_image";

    /// <summary>Web app resource input JSON key for the port the container listens on.</summary>
    public const string AppServiceContainerPortKey = "app_service_container_port";

    /// <summary>Web app resource input JSON key with the list (as a JSON string) of the workspace's environment variable keys.</summary>
    public const string EnvironmentVariableKeysKey = "environment_variables_keys";

    /// <summary>Web app resource input JSON key of the Docker Compose file path that older configurations saved.</summary>
    public const string AppServiceLegacyComposePathKey = "app_service_compose_path";

    /// <summary>Web app resource input JSON keys that older Docker Compose configurations saved and that are no longer used.</summary>
    public static readonly IReadOnlyList<string> AppServiceLegacyKeys =
    [
        "app_service_framework",
        "app_service_git_repo",
        "app_service_git_repo_visibility",
        "app_service_git_token_secret_name",
        AppServiceLegacyComposePathKey
    ];

    private static readonly JsonSerializerOptions CaseInsensitiveSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Extracts the Databricks workspace Id from the provided project.
    /// </summary>
    /// <param name="project">The Datahub project.</param>
    /// <returns>The Databricks workspace Id.</returns>
    public static string? ExtractDatabricksWorkspaceId(Datahub_Project? project)
    {
        return ExtractStringVariable(
            GetToolResource(project, TerraformTemplate.AzureDatabricksServiceTypes)?.JsonContent,
            "workspace_id");
    }

    /// <summary>
    /// Extracts the databricks url from a Datahub Project. Be sure to include the project resources in the project object.
    /// </summary>
    /// <param name="project"></param>
    /// <param name="isFrench">A flag indicating whether the Databricks preferred language is French</param>
    /// <returns>Databricks url of the project</returns>
    public static string? ExtractDatabricksUrl(Datahub_Project? project, bool? isFrench)
    {
        var databricksUrlVariable = ExtractStringVariable(
            GetToolResource(project, TerraformTemplate.AzureDatabricksServiceTypes)?.JsonContent,
            "workspace_url");

        return AddLanguageURLParameter(FormatDatabricksUrl(databricksUrlVariable), isFrench);
    }

    private static string? AddLanguageURLParameter(string? databricksURL, bool? isFrench)
    {
        if (isFrench is null || databricksURL is null)
        {
            return databricksURL;
        }

        var langParam = $"login.html?l={((isFrench == true) ? "fr" : "en")}";
        if (databricksURL.EndsWith("/"))
        {
            databricksURL = databricksURL + langParam;
        }
        else
        {
            databricksURL = databricksURL + "/" + langParam;
        }

        return databricksURL;
    }

    /// <summary>
    /// Extracts the Databricks URL from the specified project resource.
    /// </summary>
    /// <param name="projectResource">The project resource containing the JSON content.</param>
    /// <param name="isFrench">A flag indicating whether the Databricks preferred language is French</param>
    /// <returns>The extracted Databricks URL or null if not found.</returns>
    public static string? ExtractDatabricksUrl(Project_Resources2? projectResource, bool isFrench)
    {
        var databricksUrlVariable = ExtractStringVariable(
            projectResource?.JsonContent,
            "workspace_url");

        return AddLanguageURLParameter(FormatDatabricksUrl(databricksUrlVariable), isFrench);
    }

    /// <summary>
    /// Extracts the app service configuration from a Datahub Project.
    /// </summary>
    /// <param name="project">The Datahub Project to find the app service config from</param>
    /// <returns>The AppServiceConfiguration object containing the configuration info of the app service</returns>
    public static AppServiceConfiguration? ExtractAppServiceConfiguration(Datahub_Project? project)
    {
        var appServiceResource = GetToolResource(project, TerraformTemplate.AzureAppServiceServiceTypes);

        if (appServiceResource == null)
        {
            // TODO: Might be worth logging but this class seems to have all static functions and no logger.
            return null;
        }

        return ExtractAppServiceConfiguration(appServiceResource);
    }

    /// <summary>
    /// Extracts the app service configuration from a project resource.
    /// </summary>
    /// <param name="projectResource">The project resource</param>
    /// <returns>The AppServiceConfiguration object containing the configuration info of the app service</returns>
    public static AppServiceConfiguration ExtractAppServiceConfiguration(Project_Resources2? projectResource)
    {
        var appServiceContainerImage = ExtractStringVariable(
            projectResource?.InputJsonContent,
            AppServiceContainerImageKey, true) ?? string.Empty;
        var hasValidAppServiceContainerPort = int.TryParse(
            ExtractStringVariable(
                projectResource?.InputJsonContent,
                AppServiceContainerPortKey),
            out var port) && WebAppContainer.IsValidPort(port);
        var appServiceContainerPort = hasValidAppServiceContainerPort
            ? port
            : WebAppContainer.DefaultPort;
        // Web apps configured before single containers saved a Docker Compose file path and no image.
        var appServiceComposePath = ExtractStringVariable(
            projectResource?.InputJsonContent,
            AppServiceLegacyComposePathKey, true);
        var appServiceId = ExtractStringVariable(
            projectResource?.JsonContent,
            "app_service_id", true)!;
        var appServiceHostName = ExtractStringVariable(
            projectResource?.JsonContent,
            "app_service_host_name", true)!;
        return new AppServiceConfiguration
        {
            ContainerImage = appServiceContainerImage,
            ContainerPort = appServiceContainerPort,
            IsLegacyComposeConfiguration = string.IsNullOrWhiteSpace(appServiceContainerImage)
                && !string.IsNullOrWhiteSpace(appServiceComposePath),
            IsPrivateImage = projectResource is not null
                && ExtractEnvironmentVariableKeys(projectResource).Contains(WebAppContainer.RegistryPasswordAppSetting),
            Id = appServiceId,
            HostName = appServiceHostName!
        };
    }

    /// <summary>
    /// Extracts the postgres configuration from a Datahub Project.
    /// </summary>
    /// <param name="project">The Datahub_Project record to extract from</param>
    /// <returns>A PostgresConfiguration object if the resource exists, null otherwise</returns>
    public static PostgresConfiguration? ExtractPostgresConfiguration(Datahub_Project? project)
    {
        var postgresResource = GetToolResource(project, TerraformTemplate.AzurePostgresServiceTypes);
        if (postgresResource is null) return null;
        var config = ExtractPostgresConfiguration(postgresResource);

        // check if server name is present and possibly ends with a suffix. this is a workaround to get the suffix
        var serverName = ExtractStringVariable(
            postgresResource.JsonContent, PostgresConfiguration.PGSQL_JSON_SERVER_NAME);

        if (!string.IsNullOrWhiteSpace(serverName) && string.IsNullOrWhiteSpace(config.ResourceNameSuffix))
        {
            // Extract suffix from server name (e.g., "fsdh-atf2-psql-dev-001" -> "001")
            var parts = serverName.Split('-');
            if (parts.Length > 0 && parts[^1].All(char.IsDigit))
            {
                config.ResourceNameSuffix = parts[^1];
            }
        }

        return config;
    }

    /// <summary>
    /// Extracts the postgres configuration from a postgres project resource.
    /// </summary>
    /// <param name="projectResource">The terraform:azure-postgres resource to extract from</param>
    /// <returns>A PostgresConfiguration object</returns>
    public static PostgresConfiguration ExtractPostgresConfiguration(Project_Resources2? projectResource)
    {
        var postgresSku = ExtractStringVariable(
            projectResource?.InputJsonContent, PostgresConfiguration.PGSQL_JSON_SKU, true);
        var postgresSuffix = ExtractStringVariable(
            projectResource?.InputJsonContent, PostgresConfiguration.PGSQL_JSON_SUFFIX, true);

        return new PostgresConfiguration
        {
            PSQL_SKU = postgresSku!,
            ResourceNameSuffix = postgresSuffix
        };
    }

    /// <summary>
    /// Extracts the Databricks configuration from the specified project.
    /// </summary>
    /// <remarks>This method searches the project's resources for a Databricks resource and extracts
    /// configuration values from its input JSON content. If no Databricks resource is found,  the method returns <see
    /// langword="null"/>.</remarks>
    /// <param name="project">The project from which to extract the Databricks configuration.  This parameter can be <see langword="null"/>.</param>
    /// <returns>A <see cref="DatabricksConfiguration"/> object containing the extracted configuration,  or <see
    /// langword="null"/> if the project does not contain a Databricks resource.</returns>
    public static DatabricksConfiguration? ExtractDatabricksConfiguration(Datahub_Project? project)
    {
        var databricksResource = GetToolResource(project, TerraformTemplate.AzureDatabricksServiceTypes);

        if (databricksResource != null && databricksResource.InputJsonContent != null)
        {
            var databricksConfiguration = JsonSerializer.Deserialize<DatabricksConfiguration>(
                databricksResource.InputJsonContent, CaseInsensitiveSerializerOptions);

            return databricksConfiguration;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Extracts the environment variable keys from a project resource. This is made generic,
    /// so that it can be used on any resource
    /// </summary>
    /// <param name="projectResources">The project resource to get the environment variables from</param>
    /// <returns>A list of string, corresponding to the keys of the environment variables stored in the workspace keyvault</returns>
    public static IList<string> ExtractEnvironmentVariableKeys(Project_Resources2 projectResources)
    {
        var envVarsString = ExtractStringVariable(projectResources?.InputJsonContent, EnvironmentVariableKeysKey) ??
                            "[]";
        var envVars = JsonSerializer.Deserialize<List<string>>(envVarsString);
        return envVars ?? new List<string>();
    }

    /// <summary>
    /// Returns the workspace Key Vault secret name that holds a web app environment variable.
    /// Key Vault secret names can't contain underscores, so <c>MY_KEY</c> is stored as <c>my-key</c>.
    /// </summary>
    /// <param name="environmentVariableKey">The environment variable key, for example <c>MY_KEY</c>.</param>
    /// <returns>The secret name, for example <c>my-key</c>.</returns>
    public static string ToEnvironmentVariableSecretName(string environmentVariableKey) =>
        environmentVariableKey.ToLowerInvariant().Replace('_', '-');

    /// <summary>
    /// Formats a Databricks URL by adding "https://" if it's not already present.
    /// </summary>
    /// <param name="databricksUrlVariable">The Databricks URL to be formatted.</param>
    /// <returns>The formatted Databricks URL.</returns>
    private static string? FormatDatabricksUrl(string? databricksUrlVariable)
    {
        if (!databricksUrlVariable?.StartsWith("https://") ?? false)
        {
            databricksUrlVariable = $"https://{databricksUrlVariable}";
        }

        return databricksUrlVariable;
    }

    /// <summary>
    /// Extracts the Azure Postgres host from the given Datahub project.
    /// </summary>
    /// <param name="project">The Datahub project.</param>
    /// <returns>The Azure Postgres host, or null if not found.</returns>
    public static string? ExtractAzurePostgresHost(Datahub_Project? project)
    {
        return ExtractStringVariable(
            GetToolResource(project, TerraformTemplate.AzurePostgresServiceTypes)?.JsonContent,
            "postgres_dns");
    }

    /// <summary>
    /// Extracts the name of the Azure PostgreSQL database from the specified workspace.
    /// </summary>
    /// <param name="workspace">The Datahub_Project object representing the workspace.</param>
    /// <returns>The name of the Azure PostgreSQL database.</returns>
    public static string? ExtractAzurePostgresDatabaseName(Datahub_Project? workspace)
    {
        return ExtractStringVariable(
            GetToolResource(workspace, TerraformTemplate.AzurePostgresServiceTypes)?.JsonContent,
            "postgres_db_name");
    }

    /// <summary>
    /// Extracts the username secret name from the given Azure Postgres workspace.
    /// </summary>
    /// <param name="workspace">The Azure Postgres workspace from which to extract the username secret name.</param>
    /// <returns>The extracted username secret name.</returns>
    public static string? ExtractAzurePostgresUsernameSecretName(Datahub_Project? workspace)
    {
        return ExtractStringVariable(
            GetToolResource(workspace, TerraformTemplate.AzurePostgresServiceTypes)?.JsonContent,
            "postgres_secret_name_admin");
    }

    /// <summary>
    /// Extracts the name of the Azure PostgreSQL password secret from a Datahub workspace.
    /// </summary>
    /// <param name="workspace">The Datahub workspace.</param>
    /// <returns>The name of the Azure PostgreSQL password secret, or null if not found.</returns>
    public static string? ExtractAzurePostgresPasswordSecretName(Datahub_Project? workspace)
    {
        return ExtractStringVariable(
            GetToolResource(workspace, TerraformTemplate.AzurePostgresServiceTypes)?.JsonContent,
            "postgres_secret_name_password");
    }

    /// <summary>
    /// Extracts the resource group name associated with a workspace from the provided project.
    /// </summary>
    /// <param name="workspace">The Datahub project containing the workspace information.</param>
    /// <returns>The resource group name of the workspace if available; otherwise, null.</returns>
    public static string? ExtractWorkspaceResourceGroupName(Datahub_Project? workspace)
    {
        return ExtractStringVariable(
            GetWorkspaceTemplateResource(workspace)?.JsonContent,
            "resource_group_name");
    }

    /// <summary>
    /// Extracts the Azure Storage Account name from the provided project.
    /// </summary>
    /// <param name="workspace">The Datahub project.</param>
    /// <returns>The Azure Storage Account name, or null if not found.</returns>
    public static string? ExtractAzureStorageAccountName(Datahub_Project? workspace)
    {
        return ExtractStringVariable(
            GetWorkspaceTemplateResource(workspace)?.JsonContent,
            "storage_account");
    }

    private static Project_Resources2? GetWorkspaceTemplateResource(Datahub_Project? workspace) =>
        workspace?.Resources?.FirstOrDefault(r => TerraformTemplate.WorkspaceTemplateServiceTypes.Contains(r.ResourceType));

    // A tool is either its base or its enhanced (Protected B) template, e.g. TerraformTemplate.AzureDatabricksServiceTypes.
    private static Project_Resources2? GetToolResource(Datahub_Project? workspace, string[] serviceTypes) =>
        workspace?.Resources?.FirstOrDefault(r => serviceTypes.Contains(r.ResourceType));

    private static Project_Resources2? GetProjectResource(Datahub_Project? workspace, string terraformTemplateName)
    {
        var fullTemplateName = TerraformTemplate.GetTerraformServiceType(terraformTemplateName);
        return workspace?.Resources?.FirstOrDefault(r => r.ResourceType == fullTemplateName);
    }

    /// <summary>
    /// Checks if a specified resource has been requested for the given workspace.
    /// </summary>
    /// <param name="workspace">The Datahub workspace.</param>
    /// <param name="terraformTemplateName">The template name for the resource. See <see cref="TerraformTemplate"/> for template names.</param>
    /// <returns>True if the resource has been requested and not deleted</returns>
    public static bool IsResourceRequested(Datahub_Project? workspace, string terraformTemplateName)
    {
        var resource = GetProjectResource(workspace, terraformTemplateName);
        if (resource is null)
        {
            return false;
        }

        return TerraformStatus.CreatedOrInProcessOf(resource.Status);
    }

    /// <summary>
    /// Checks if a tool has been requested for the given workspace, in either of its templates.
    /// </summary>
    /// <param name="workspace">The Datahub workspace.</param>
    /// <param name="serviceTypes">The tool's service types, e.g. <see cref="TerraformTemplate.AzureAppServiceServiceTypes"/>.</param>
    /// <returns>True if the resource has been requested and not deleted</returns>
    public static bool IsResourceRequested(Datahub_Project? workspace, string[] serviceTypes)
    {
        var resource = GetToolResource(workspace, serviceTypes);
        return resource is not null && TerraformStatus.CreatedOrInProcessOf(resource.Status);
    }

    /// <summary>
    /// Extracts a string variable from the given JSON content based on the variable name.
    /// </summary>
    /// <param name="projectResourceJsonContent">The JSON content from which to extract the variable.</param>
    /// <param name="variableName">The name of the variable to extract.</param>
    /// <param name="isRequired">Indicates whether the variable is required. If true and the variable is not found, an exception may be thrown.</param>
    /// <returns>The extracted string variable.</returns>
    private static string? ExtractStringVariable(string? projectResourceJsonContent, string variableName, bool isRequired = false)
    {
        if (isRequired && string.IsNullOrWhiteSpace(projectResourceJsonContent))
            throw new ArgumentException($"The project resource JSON content is required to extract the variable '{variableName}'.");
        if (string.IsNullOrWhiteSpace(projectResourceJsonContent))
            return null;

        var deserializeOptions = CaseInsensitiveSerializerOptions;

        var jsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(projectResourceJsonContent, deserializeOptions);

        if (!jsonContent?.ContainsKey(variableName) ?? true)
            return null;

        var variable = jsonContent?[variableName];

        return variable;
    }
}
