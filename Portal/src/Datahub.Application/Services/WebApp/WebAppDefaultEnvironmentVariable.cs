namespace Datahub.Application.Services.WebApp
{
    /// <summary>
    /// An environment variable the portal sets on a workspace web app besides the user's own, as shown to the user.
    /// </summary>
    /// <param name="Key">The variable name, for example <c>FSDH_WORKSPACE</c>.</param>
    /// <param name="Value">The value, or null when it comes from a Key Vault secret.</param>
    /// <param name="KeyVaultSecretName">The workspace Key Vault secret the value comes from, or null for a plain value.</param>
    public sealed record WebAppDefaultEnvironmentVariable(string Key, string? Value, string? KeyVaultSecretName = null);
}
