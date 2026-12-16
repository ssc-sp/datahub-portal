using Datahub.Core.Model.Context;
using Datahub.Core.Model.Datahub;
using Datahub.Core.Model.Projects;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;

namespace Datahub.Application.Services.WebApp
{
    public interface IWorkspaceWebAppManagementService
    {
        /// <summary>Applies the environment variables (see <see cref="SetAppSettings"/>), then starts the web app.</summary>
        public Task<bool> Start(string webAppId, string workspaceAcronym, string? webAppUrl = null);
        public Task<bool> Start(string webAppId);
        public Task<bool> Stop(string webAppId);
        /// <summary>Applies the environment variables (see <see cref="SetAppSettings"/>), then restarts the web app.</summary>
        public Task<bool> Restart(string webAppId, string workspaceAcronym, string? webAppUrl = null);
        public Task<bool> Restart(string webAppId);
        public Task<bool> GetState(string webAppId);
        /// <summary>
        /// Applies the workspace environment variables to the web app, with the default ones
        /// (workspace, web app address and, once synced, the database connection).
        /// </summary>
        /// <param name="webAppUrl">The web app's address through the portal; when null, FSDH_APP_PATH is left as it is.</param>
        public Task SetAppSettings(string workspaceAcronym, string webAppId, string? webAppUrl = null);
        public Task<Dictionary<string, string>> GetAppSettings(string webAppId);
        public Task SaveConfiguration(string workspaceAcronym, AppServiceConfiguration configuration);
        public Task FillSystemConfiguration(string workspaceAcronym, AppServiceConfiguration configuration);
        public Task Configure(string workspaceAcronym, AppServiceConfiguration configuration, string? webAppUrl = null);

        /// <summary>
        /// Turns the database connection variables on when the workspace has a PostgreSQL database, or off when it
        /// doesn't. They are added, updated or removed at the next start or restart.
        /// </summary>
        /// <returns>True when the workspace has a database.</returns>
        public Task<bool> SyncDatabaseEnvironmentVariables(string workspaceAcronym);

        /// <summary>Returns whether the web app gets the database connection variables.</summary>
        public Task<bool> IsDatabaseEnvironmentVariablesEnabled(string workspaceAcronym);

        /// <summary>
        /// Returns the default environment variables the web app gets at its next start or restart, for display.
        /// Values from Key Vault are given by secret name only. The user's own variables are not left out.
        /// </summary>
        /// <param name="webAppUrl">The web app's address through the portal, shown as FSDH_APP_PATH.</param>
        public Task<IReadOnlyList<WebAppDefaultEnvironmentVariable>> GetDefaultEnvironmentVariables(string workspaceAcronym, string? webAppUrl);
        public Task<Project_Resources2> GetResource(DatahubProjectDBContext dbContext, string workspaceAcronym);
        public Task<Project_Resources2> GetResource(string workspaceAcronym);
        
    }
}