using Datahub.Application.Services.WebApp;
using Datahub.Core.Model.Projects;
using Datahub.Core.Utils;
using Datahub.Shared;
using Datahub.Shared.Entities;

namespace Datahub.Infrastructure.Services.WebApp
{
    /// <summary>
    /// The environment variables the portal sets on a workspace web app besides the user's own:
    /// the workspace details, always, and the workspace database connection details once the user syncs them.
    /// </summary>
    public static class WebAppDefaultEnvironmentVariables
    {
        /// <summary>The workspace acronym.</summary>
        public const string WorkspaceKey = "FSDH_WORKSPACE";

        /// <summary>The web app's address through the portal, for example <c>https://portal/app/ABC1/</c>.</summary>
        public const string AppPathKey = "FSDH_APP_PATH";

        public const string PostgresHostKey = "PGHOST";
        public const string PostgresPortKey = "PGPORT";
        public const string PostgresDatabaseKey = "PGDATABASE";
        public const string PostgresUserKey = "PGUSER";
        public const string PostgresPasswordKey = "PGPASSWORD";

        /// <summary>The port of every workspace PostgreSQL server.</summary>
        public const string PostgresPort = "5432";

        /// <summary>
        /// Web app resource input JSON key that records whether the user synced the database variables
        /// while the workspace had a PostgreSQL database (<c>"true"</c>) or not.
        /// </summary>
        public const string DatabaseVariablesEnabledKey = "database_environment_variables_enabled";

        /// <summary>The database connection variables, in the order they are documented.</summary>
        public static readonly IReadOnlyList<string> DatabaseKeys =
            [PostgresHostKey, PostgresPortKey, PostgresDatabaseKey, PostgresUserKey, PostgresPasswordKey];

        /// <summary>
        /// Returns the connection details of the workspace PostgreSQL database, or null when the workspace has
        /// no database: no resource, a resource being deleted or deleted, or no server name yet.
        /// </summary>
        /// <param name="workspace">The workspace, with its resources loaded.</param>
        /// <returns>The connection details, or null.</returns>
        public static PostgresConnection? GetPostgresConnection(Datahub_Project? workspace)
        {
            var resource = workspace?.Resources?.FirstOrDefault(r =>
                TerraformTemplate.AzurePostgresServiceTypes.Contains(r.ResourceType));
            if (resource is null || (resource.Status is not null && TerraformStatus.DeletedOrInProcessOf(resource.Status)))
            {
                return null;
            }

            var host = TerraformVariableExtraction.ExtractAzurePostgresHost(workspace);
            if (string.IsNullOrWhiteSpace(host))
            {
                return null;
            }

            return new PostgresConnection(
                host.Trim(),
                TerraformVariableExtraction.ExtractAzurePostgresDatabaseName(workspace),
                TerraformVariableExtraction.ExtractAzurePostgresUsernameSecretName(workspace),
                TerraformVariableExtraction.ExtractAzurePostgresPasswordSecretName(workspace));
        }

        /// <summary>
        /// Returns the default variables to apply to the web app. A null value means the variable is removed.
        /// Variables the user defined (<paramref name="userKeys"/>) are left out, so they are never changed.
        /// </summary>
        /// <param name="workspaceAcronym">The workspace acronym.</param>
        /// <param name="webAppUrl">The web app's address through the portal; when null, <see cref="AppPathKey"/> is left as it is.</param>
        /// <param name="keyVaultName">The workspace Key Vault, which holds the database secrets.</param>
        /// <param name="databaseVariablesEnabled">Whether the user synced the database variables.</param>
        /// <param name="postgres">The workspace database, or null when there is none.</param>
        /// <param name="userKeys">The keys of the user's own environment variables.</param>
        /// <returns>The variables to set (with a value) or remove (null).</returns>
        public static Dictionary<string, string?> Build(string workspaceAcronym, string? webAppUrl, string keyVaultName,
            bool databaseVariablesEnabled, PostgresConnection? postgres, IEnumerable<string> userKeys)
        {
            // The database variables that aren't described are removed from the web app.
            var variables = DatabaseKeys.ToDictionary(key => key, _ => (string?)null);
            foreach (var variable in Describe(workspaceAcronym, webAppUrl, databaseVariablesEnabled, postgres))
            {
                variables[variable.Key] = variable.KeyVaultSecretName is null
                    ? variable.Value
                    : BuildKeyVaultReference(keyVaultName, variable.KeyVaultSecretName);
            }

            foreach (var key in userKeys)
            {
                variables.Remove(key);
            }

            return variables;
        }

        /// <summary>
        /// Returns the default variables the web app gets, in display order, with Key Vault values given by secret name.
        /// The user's own variables are not left out: <see cref="Build"/> does that when applying them.
        /// </summary>
        /// <param name="workspaceAcronym">The workspace acronym.</param>
        /// <param name="webAppUrl">The web app's address through the portal; when null, <see cref="AppPathKey"/> is left out.</param>
        /// <param name="databaseVariablesEnabled">Whether the user synced the database variables.</param>
        /// <param name="postgres">The workspace database, or null when there is none.</param>
        /// <returns>The variables the web app gets.</returns>
        public static IReadOnlyList<WebAppDefaultEnvironmentVariable> Describe(string workspaceAcronym, string? webAppUrl,
            bool databaseVariablesEnabled, PostgresConnection? postgres)
        {
            var variables = new List<WebAppDefaultEnvironmentVariable> { new(WorkspaceKey, workspaceAcronym) };

            if (!string.IsNullOrWhiteSpace(webAppUrl))
            {
                variables.Add(new(AppPathKey, webAppUrl));
            }

            if (databaseVariablesEnabled && postgres is not null)
            {
                variables.AddRange(DescribeDatabaseVariables(postgres));
            }

            return variables;
        }

        /// <summary>
        /// Applies <paramref name="variables"/> to the web app settings: sets those with a value and removes those without.
        /// </summary>
        /// <param name="appSettings">The web app's application settings.</param>
        /// <param name="variables">The variables from <see cref="Build"/>.</param>
        public static void Apply(IDictionary<string, string> appSettings, IReadOnlyDictionary<string, string?> variables)
        {
            foreach (var (key, value) in variables)
            {
                if (value is null)
                {
                    appSettings.Remove(key);
                }
                else
                {
                    appSettings[key] = value;
                }
            }
        }

        /// <summary>Returns the App Service Key Vault reference to a secret.</summary>
        /// <param name="keyVaultName">The Key Vault name.</param>
        /// <param name="secretName">The secret name.</param>
        /// <returns>The reference, resolved by App Service with the web app's identity.</returns>
        public static string BuildKeyVaultReference(string keyVaultName, string secretName) =>
            $"@Microsoft.KeyVault(VaultName={keyVaultName};SecretName={secretName})";

        /// <summary>Reads the database variables flag from the web app resource input JSON.</summary>
        /// <param name="inputJson">The web app resource input JSON.</param>
        /// <returns>True when the user synced the database variables while the workspace had a database.</returns>
        public static bool IsDatabaseVariablesEnabled(IReadOnlyDictionary<string, string>? inputJson) =>
            inputJson is not null
            && inputJson.TryGetValue(DatabaseVariablesEnabledKey, out var value)
            && bool.TryParse(value, out var enabled)
            && enabled;

        /// <summary>
        /// Returns the database connection variables. A value or secret name missing from the database resource
        /// leaves that variable out rather than pointing at nothing.
        /// </summary>
        private static IEnumerable<WebAppDefaultEnvironmentVariable> DescribeDatabaseVariables(PostgresConnection postgres)
        {
            yield return new(PostgresHostKey, postgres.Host);
            yield return new(PostgresPortKey, PostgresPort);

            if (!string.IsNullOrWhiteSpace(postgres.DatabaseName))
            {
                yield return new(PostgresDatabaseKey, postgres.DatabaseName);
            }

            if (!string.IsNullOrWhiteSpace(postgres.UsernameSecretName))
            {
                yield return new(PostgresUserKey, null, postgres.UsernameSecretName);
            }

            if (!string.IsNullOrWhiteSpace(postgres.PasswordSecretName))
            {
                yield return new(PostgresPasswordKey, null, postgres.PasswordSecretName);
            }
        }
    }

    /// <summary>The connection details of a workspace PostgreSQL database. The user and password are Key Vault secret names.</summary>
    public sealed record PostgresConnection(string Host, string? DatabaseName, string? UsernameSecretName, string? PasswordSecretName);
}
