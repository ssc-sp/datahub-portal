using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.AppService;
using Azure.ResourceManager.AppService.Models;
using Datahub.Application.Configuration;
using Datahub.Application.Services.Security;
using Datahub.Application.Services.WebApp;
using Datahub.Core.Model.Context;
using Datahub.Core.Model.Datahub;
using Datahub.Core.Model.Projects;
using Datahub.Core.Utils;
using Datahub.Shared.Clients;
using Datahub.Shared.Configuration;
using Datahub.Shared.Entities;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.Services.Common;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Datahub.Infrastructure.Services.WebApp
{
    public class WorkspaceWebAppManagementService : IWorkspaceWebAppManagementService
    {
        private readonly ArmClient _armClient;
        private readonly IAzureConfiguration _configuration;
        private readonly IDbContextFactory<DatahubProjectDBContext> _dbContextFactory;
        private readonly IKeyVaultUserService _keyVaultUserService;
        private readonly ILogger<WorkspaceWebAppManagementService> _logger;

        public WorkspaceWebAppManagementService(IAzureConfiguration portalConfiguration,
            [FromKeyedServices(SystemTokenCredentialServiceKeys.Infra)] ISystemTokenCredentialService infraTokenCredentialService,
            IDbContextFactory<DatahubProjectDBContext> dbContextFactory,
            IKeyVaultUserService keyVaultUserService, ILogger<WorkspaceWebAppManagementService> logger)
        {
            _configuration = portalConfiguration;
            _dbContextFactory = dbContextFactory;
            _keyVaultUserService = keyVaultUserService;
            _logger = logger;
            _armClient = new ArmClient(infraTokenCredentialService.GetTokenCredential());
        }

        public async Task<bool> Start(string webAppId, string workspaceAcronym, string? webAppUrl = null)
        {
            if (!string.IsNullOrEmpty(workspaceAcronym))
            {
                // best-effort; swallow exceptions so UI doesn't crash
                try
                {
                    await SetAppSettings(workspaceAcronym, webAppId, webAppUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to apply app settings before start for webAppId={WebAppId}", webAppId);
                }
            }

            return await Start(webAppId);
        }

        public async Task<bool> Start(string webAppId)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                if (webAppResource is null)
                {
                    _logger.LogWarning("Web app resource not found for id {WebAppId}", webAppId);
                    return false;
                }

                var response = await webAppResource.StartAsync();
                return !response.IsError;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when starting web app {WebAppId}", webAppId);
                return false;
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when starting web app {WebAppId}", webAppId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when starting web app {WebAppId}", webAppId);
                return false;
            }
        }

        public async Task<bool> Stop(string webAppId)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                if (webAppResource is null)
                {
                    _logger.LogWarning("Web app resource not found for id {WebAppId}", webAppId);
                    return false;
                }

                var response = await webAppResource.StopAsync();
                return !response.IsError;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when stopping web app {WebAppId}", webAppId);
                return false;
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when stopping web app {WebAppId}", webAppId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when stopping web app {WebAppId}", webAppId);
                return false;
            }
        }

        public async Task<bool> Restart(string webAppId, string workspaceAcronym, string? webAppUrl = null)
        {
            if (!string.IsNullOrEmpty(workspaceAcronym))
            {
                try
                {
                    await SetAppSettings(workspaceAcronym, webAppId, webAppUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to apply app settings before restart for webAppId={WebAppId}", webAppId);
                }
            }

            return await Restart(webAppId);
        }

        public async Task<bool> Restart(string webAppId)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                if (webAppResource is null)
                {
                    _logger.LogWarning("Web app resource not found for id {WebAppId}", webAppId);
                    return false;
                }

                var response = await webAppResource.RestartAsync();
                return !response.IsError;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when restarting web app {WebAppId}", webAppId);
                return false;
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when restarting web app {WebAppId}", webAppId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when restarting web app {WebAppId}", webAppId);
                return false;
            }
        }

        public async Task<bool> GetState(string webAppId)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                if (webAppResource.HasData && webAppResource.Data.State == "Running")
                {
                    return true;
                }

                return false;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when reading state for web app {WebAppId}", webAppId);
                return false;
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when reading state for web app {WebAppId}", webAppId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when reading state for web app {WebAppId}", webAppId);
                return false;
            }
        }

        public async Task FillSystemConfiguration(string workspaceAcronym, AppServiceConfiguration config)
        {
            using var context = await _dbContextFactory.CreateDbContextAsync();
            var projectResource = await GetResource(context, workspaceAcronym);
            var json = JsonSerializer.Deserialize<Dictionary<string, string>>(projectResource.JsonContent);
            config.Id = json["app_service_id"];
            config.HostName = json["app_service_hostname"];
        }

        /// <summary>
        /// Applies the workspace environment variables to the web app: the user's own, as Key Vault references,
        /// and the defaults from <see cref="WebAppDefaultEnvironmentVariables"/>, which never replace the user's.
        /// </summary>
        public async Task SetAppSettings(string workspaceAcronym, string webAppId, string? webAppUrl = null)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                if (webAppResource is null)
                {
                    _logger.LogWarning("Web app resource not found when setting app settings for id {WebAppId}", webAppId);
                    return;
                }

                using var ctx = await _dbContextFactory.CreateDbContextAsync();

                var workspace = await LoadWorkspace(ctx, workspaceAcronym);
                var projectResource = GetAppServiceResource(workspace);
                var envVarKeys = TerraformVariableExtraction.ExtractEnvironmentVariableKeys(projectResource);
                var appSettings = await GetAzureAppSettings(webAppId);
                var keyVaultName = _keyVaultUserService.GetVaultName(workspaceAcronym,
                    _configuration.EnvironmentName);

                foreach (var key in envVarKeys)
                {
                    appSettings.Properties[key] = BuildEnvironmentVariableReference(keyVaultName, key);
                }

                var defaults = WebAppDefaultEnvironmentVariables.Build(workspaceAcronym, webAppUrl, keyVaultName,
                    WebAppDefaultEnvironmentVariables.IsDatabaseVariablesEnabled(ReadInputJson(projectResource)),
                    WebAppDefaultEnvironmentVariables.GetPostgresConnection(workspace), envVarKeys);
                WebAppDefaultEnvironmentVariables.Apply(appSettings.Properties, defaults);

                await webAppResource.UpdateApplicationSettingsAsync(appSettings);
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when setting app settings for web app {WebAppId}", webAppId);
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when setting app settings for web app {WebAppId}", webAppId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when setting app settings for web app {WebAppId}", webAppId);
            }
        }

        public async Task<Dictionary<string, string>> GetAppSettings(string webAppId)
        {
            try
            {
                var appSettings = await GetAzureAppSettings(webAppId);
                return appSettings.Properties.ToDictionary();
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when getting app settings for web app {WebAppId}", webAppId);
                return new Dictionary<string, string>();
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "Invalid resource id format when getting app settings for web app {WebAppId}", webAppId);
                return new Dictionary<string, string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when getting app settings for web app {WebAppId}", webAppId);
                return new Dictionary<string, string>();
            }
        }

        internal async Task<AppServiceConfigurationDictionary> GetAzureAppSettings(string webAppId)
        {
            try
            {
                var webAppResource = await GetWebAppAzureResource(webAppId);
                var appSettingsResponse = await webAppResource.GetApplicationSettingsAsync();
                if (!appSettingsResponse.HasValue)
                {
                    throw new Exception($"App settings not found for web app {webAppId}");
                }

                var appSettings = appSettingsResponse.Value;
                if (appSettings == null)
                {
                    throw new Exception($"Could not get app settings for web app {webAppId}");
                }

                return appSettings;
            }
            catch (RequestFailedException ex)
            {
                _logger.LogWarning(ex, "Azure Request failed when retrieving app settings for web app {WebAppId}", webAppId);
                throw;
            }
        }

        public async Task SaveConfiguration(string workspaceAcronym, AppServiceConfiguration config)
        {
            using var context = await _dbContextFactory.CreateDbContextAsync();

            var projectResource = await GetResource(context, workspaceAcronym);
            var inputJson = JsonSerializer.Deserialize<Dictionary<string, string>>(projectResource.InputJsonContent);
            inputJson = ApplyContainerConfiguration(inputJson, config);

            if (config.IsPrivateImage)
            {
                await StoreRegistryCredentials(workspaceAcronym, config);
            }

            projectResource.InputJsonContent = JsonSerializer.Serialize(ApplyRegistryCredentialKeys(inputJson, config.IsPrivateImage));

            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Saves new private registry credentials as workspace environment variables in the workspace Key Vault,
        /// where the environment variables table also reads and updates them. An empty value keeps the saved one.
        /// </summary>
        private async Task StoreRegistryCredentials(string workspaceAcronym, AppServiceConfiguration config)
        {
            var credentials = new Dictionary<string, string?>
            {
                [WebAppContainer.RegistryUsernameAppSetting] = config.RegistryUsername?.Trim(),
                [WebAppContainer.RegistryPasswordAppSetting] = config.RegistryPassword?.Trim()
            };

            foreach (var (key, value) in credentials)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    await _keyVaultUserService.StoreOrUpdateSecret(workspaceAcronym,
                        TerraformVariableExtraction.ToEnvironmentVariableSecretName(key), value);
                }
            }
        }

        /// <summary>
        /// Adds the private registry credentials to the web app's environment variable keys for a private image,
        /// or removes them for a public one.
        /// </summary>
        internal static Dictionary<string, string> ApplyRegistryCredentialKeys(Dictionary<string, string> inputJson, bool isPrivateImage)
        {
            var keys = inputJson.TryGetValue(TerraformVariableExtraction.EnvironmentVariableKeysKey, out var keysJson)
                        && !string.IsNullOrWhiteSpace(keysJson)
                ? JsonSerializer.Deserialize<List<string>>(keysJson) ?? []
                : [];

            var changed = false;
            foreach (var key in WebAppContainer.RegistryCredentialAppSettings)
            {
                if (isPrivateImage && !keys.Contains(key))
                {
                    keys.Add(key);
                    changed = true;
                }
                else if (!isPrivateImage)
                {
                    changed |= keys.Remove(key);
                }
            }

            if (changed)
            {
                inputJson[TerraformVariableExtraction.EnvironmentVariableKeysKey] = JsonSerializer.Serialize(keys);
            }

            return inputJson;
        }

        /// <summary>
        /// Writes the container image and port into the web app resource's input JSON and removes the keys that
        /// older Docker Compose configurations saved.
        /// </summary>
        internal static Dictionary<string, string> ApplyContainerConfiguration(Dictionary<string, string>? inputJson, AppServiceConfiguration config)
        {
            inputJson ??= new Dictionary<string, string>();
            foreach (var legacyKey in TerraformVariableExtraction.AppServiceLegacyKeys)
            {
                inputJson.Remove(legacyKey);
            }

            inputJson[TerraformVariableExtraction.AppServiceContainerImageKey] = config.ContainerImage.Trim();
            inputJson[TerraformVariableExtraction.AppServiceContainerPortKey] = config.ContainerPort.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return inputJson;
        }

        /// <summary>
        /// Deploys the configured image to the web app as a single container: sets the image, the registry and the
        /// port, applies the workspace's environment variables and restarts the web app.
        /// </summary>
        public async Task Configure(string workspaceAcronym, AppServiceConfiguration configuration, string? webAppUrl = null)
        {
            if (!WebAppContainer.IsValidImage(configuration.ContainerImage))
            {
                throw new ArgumentException($"The container image '{configuration.ContainerImage}' is not valid.", nameof(configuration));
            }

            if (!WebAppContainer.IsValidPort(configuration.ContainerPort))
            {
                throw new ArgumentException($"The container port '{configuration.ContainerPort}' is not valid.", nameof(configuration));
            }

            if (string.IsNullOrWhiteSpace(configuration.Id))
            {
                throw new InvalidOperationException($"The web app for workspace {workspaceAcronym} is not provisioned.");
            }

            var image = configuration.ContainerImage.Trim();
            var webAppResource = await GetWebAppAzureResource(configuration.Id);

            var siteConfig = await webAppResource.GetWebSiteConfig().GetAsync();
            await siteConfig.Value.UpdateAsync(new SiteConfigData
            {
                LinuxFxVersion = WebAppContainer.GetLinuxFxVersion(image)
            });

            var appSettings = await GetAzureAppSettings(configuration.Id);
            appSettings.Properties[WebAppContainer.PortAppSetting] =
                configuration.ContainerPort.ToString(System.Globalization.CultureInfo.InvariantCulture);
            appSettings.Properties[WebAppContainer.RegistryUrlAppSetting] = WebAppContainer.GetRegistryUrl(image);
            if (!configuration.IsPrivateImage)
            {
                // A public image is pulled without credentials. For a private image, the restart below sets them
                // as references to the workspace environment variables.
                foreach (var key in WebAppContainer.RegistryCredentialAppSettings)
                {
                    appSettings.Properties[key] = string.Empty;
                }
            }

            await webAppResource.UpdateApplicationSettingsAsync(appSettings);

            _logger.LogInformation("Web app {WebAppId} of workspace {WorkspaceAcronym} set to run {Image} on port {Port}",
                configuration.Id, workspaceAcronym, image, configuration.ContainerPort);

            if (!await Restart(configuration.Id, workspaceAcronym, webAppUrl))
            {
                throw new InvalidOperationException($"The web app for workspace {workspaceAcronym} was configured but did not restart.");
            }
        }

        private async Task<WebSiteResource> GetWebAppAzureResource(string webAppId)
        {
            var resourceIdentifier = new ResourceIdentifier(webAppId);
            var webAppResource = _armClient.GetWebSiteResource(resourceIdentifier);
            if (webAppResource == null)
            {
                throw new Exception($"Web app with id {webAppId} not found.");
            }

            var response = await webAppResource.GetAsync();
            if (response.Value == null)
            {
                throw new Exception($"Web app with id {webAppId} not found.");
            }

            return response.Value;
        }

        /// <summary>
        /// Returns the Key Vault reference for a web app environment variable. The secret is stored under
        /// the Key Vault form of the key (<c>MY_KEY</c> is stored as <c>my-key</c>), as the environment variables table saves it.
        /// </summary>
        internal static string BuildEnvironmentVariableReference(string keyVaultName, string environmentVariableKey) =>
            $"@Microsoft.KeyVault(VaultName={keyVaultName};SecretName={TerraformVariableExtraction.ToEnvironmentVariableSecretName(environmentVariableKey)})";

        public async Task<Project_Resources2> GetResource(DatahubProjectDBContext context, string workspaceAcronym) =>
            GetAppServiceResource(await LoadWorkspace(context, workspaceAcronym));

        /// <summary>
        /// Records whether the web app gets the database connection variables: on when the workspace has a
        /// PostgreSQL database, off when it doesn't. They are added, updated or removed at the next start or restart.
        /// </summary>
        /// <returns>True when the workspace has a database, so the variables will be set.</returns>
        public async Task<bool> SyncDatabaseEnvironmentVariables(string workspaceAcronym)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            var workspace = await LoadWorkspace(context, workspaceAcronym);
            var projectResource = GetAppServiceResource(workspace);
            var hasDatabase = WebAppDefaultEnvironmentVariables.GetPostgresConnection(workspace) is not null;

            // Only this key changes; the rest of the input JSON is kept as it is.
            var inputJson = string.IsNullOrWhiteSpace(projectResource.InputJsonContent)
                ? new JsonObject()
                : JsonNode.Parse(projectResource.InputJsonContent) as JsonObject ?? new JsonObject();
            inputJson[WebAppDefaultEnvironmentVariables.DatabaseVariablesEnabledKey] = hasDatabase ? "true" : "false";
            projectResource.InputJsonContent = inputJson.ToJsonString();
            await context.SaveChangesAsync();

            _logger.LogInformation("Database environment variables for the web app of workspace {WorkspaceAcronym} turned {State}",
                workspaceAcronym, hasDatabase ? "on" : "off");
            return hasDatabase;
        }

        /// <summary>Returns whether the web app gets the database connection variables.</summary>
        public async Task<bool> IsDatabaseEnvironmentVariablesEnabled(string workspaceAcronym)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            var workspace = await LoadWorkspace(context, workspaceAcronym);
            return WebAppDefaultEnvironmentVariables.IsDatabaseVariablesEnabled(ReadInputJson(GetAppServiceResource(workspace)))
                && WebAppDefaultEnvironmentVariables.GetPostgresConnection(workspace) is not null;
        }

        /// <summary>
        /// Returns the default environment variables the web app gets at its next start or restart, for display.
        /// Uses the same rules as <see cref="SetAppSettings"/>, without calling Azure.
        /// </summary>
        public async Task<IReadOnlyList<WebAppDefaultEnvironmentVariable>> GetDefaultEnvironmentVariables(string workspaceAcronym, string? webAppUrl)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            var workspace = await LoadWorkspace(context, workspaceAcronym);
            return WebAppDefaultEnvironmentVariables.Describe(workspaceAcronym, webAppUrl,
                WebAppDefaultEnvironmentVariables.IsDatabaseVariablesEnabled(ReadInputJson(GetAppServiceResource(workspace))),
                WebAppDefaultEnvironmentVariables.GetPostgresConnection(workspace));
        }

        private static async Task<Datahub_Project> LoadWorkspace(DatahubProjectDBContext context, string workspaceAcronym) =>
            await context.Projects
                .Include(x => x.Resources)
                .FirstOrDefaultAsync(x => x.Project_Acronym_CD == workspaceAcronym)
            ?? throw new Exception($"Workspace with acronym {workspaceAcronym} not found");

        private static Project_Resources2 GetAppServiceResource(Datahub_Project workspace) =>
            workspace.Resources?.FirstOrDefault(x => TerraformTemplate.AzureAppServiceServiceTypes.Contains(x.ResourceType))
            ?? throw new Exception($"Azure App Service resource not found for workspace {workspace.Project_Acronym_CD}");

        /// <summary>Reads the resource input JSON as strings; values that aren't strings are kept as their JSON text.</summary>
        internal static Dictionary<string, string> ReadInputJson(Project_Resources2 resource)
        {
            if (string.IsNullOrWhiteSpace(resource.InputJsonContent))
            {
                return new Dictionary<string, string>();
            }

            var json = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(resource.InputJsonContent) ?? [];
            return json.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.ValueKind == JsonValueKind.String ? pair.Value.GetString()! : pair.Value.GetRawText());
        }

        public async Task<Project_Resources2> GetResource(string workspaceAcronym)
        {
            await using var context = await _dbContextFactory.CreateDbContextAsync();
            return await GetResource(context, workspaceAcronym);
        }
    }
}
