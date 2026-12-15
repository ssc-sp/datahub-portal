using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Datahub.Shared.Entities.WorkspaceToolConfiguration;

/// <summary>
/// Rules and Azure App Service settings for a workspace web app that runs a single container.
/// </summary>
public static partial class WebAppContainer
{
    /// <summary>The port used when none is given. Docker Compose web apps were always served on port 80.</summary>
    public const int DefaultPort = 80;

    public const int MinPort = 1;
    public const int MaxPort = 65535;

    /// <summary>The registry an image comes from when its name has no registry host, for example <c>nginx:1.27</c>.</summary>
    public const string DockerHubRegistryUrl = "https://index.docker.io";

    /// <summary>App setting that tells App Service which port the container listens on.</summary>
    public const string PortAppSetting = "WEBSITES_PORT";

    /// <summary>App setting that tells App Service which registry to pull the image from.</summary>
    public const string RegistryUrlAppSetting = "DOCKER_REGISTRY_SERVER_URL";

    /// <summary>App setting and workspace environment variable with the username for a private registry.</summary>
    public const string RegistryUsernameAppSetting = "DOCKER_REGISTRY_SERVER_USERNAME";

    /// <summary>App setting and workspace environment variable with the password or access token for a private registry.</summary>
    public const string RegistryPasswordAppSetting = "DOCKER_REGISTRY_SERVER_PASSWORD";

    /// <summary>The environment variables that hold the credentials for a private registry.</summary>
    public static readonly IReadOnlyList<string> RegistryCredentialAppSettings =
        [RegistryUsernameAppSetting, RegistryPasswordAppSetting];

    /// <summary>
    /// Returns true when <paramref name="image"/> is a container image reference such as
    /// <c>nginx</c>, <c>nginx:1.27</c> or <c>ghcr.io/org/app:latest</c>, with an optional <c>@sha256:</c> digest.
    /// A URL (with a scheme) or a value with spaces is not an image reference.
    /// </summary>
    /// <param name="image">The image reference to check.</param>
    /// <returns>True when the value is a valid image reference.</returns>
    public static bool IsValidImage(string? image) =>
        !string.IsNullOrWhiteSpace(image) && ImageReferenceRegex().IsMatch(image);

    /// <summary>Returns true when <paramref name="port"/> is a TCP port number.</summary>
    /// <param name="port">The port to check.</param>
    /// <returns>True when the port is between <see cref="MinPort"/> and <see cref="MaxPort"/>.</returns>
    public static bool IsValidPort(int port) => port is >= MinPort and <= MaxPort;

    /// <summary>
    /// Returns the URL of the registry the image is pulled from. The first part of the name is a registry host
    /// when it contains a dot or a port, or is <c>localhost</c>; otherwise the image is on Docker Hub.
    /// </summary>
    /// <param name="image">A valid image reference.</param>
    /// <returns>The registry URL, for example <c>https://ghcr.io</c>.</returns>
    public static string GetRegistryUrl(string image)
    {
        var slash = image.IndexOf('/');
        if (slash > 0)
        {
            var firstPart = image[..slash];
            if (firstPart.Contains('.') || firstPart.Contains(':') || firstPart == "localhost")
            {
                return $"https://{firstPart}";
            }
        }

        return DockerHubRegistryUrl;
    }

    /// <summary>Returns the App Service <c>linuxFxVersion</c> value that runs <paramref name="image"/> as a single container.</summary>
    /// <param name="image">A valid image reference.</param>
    /// <returns>The <c>linuxFxVersion</c> value, for example <c>DOCKER|nginx:1.27</c>.</returns>
    public static string GetLinuxFxVersion(string image) => $"DOCKER|{image}";

    // registry host (optional) / path components [: tag] [@sha256: digest]
    [GeneratedRegex(
        @"^(?:(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?)*(?::[0-9]+)?/)?" +
        @"[a-z0-9]+(?:(?:[._]|__|-+)[a-z0-9]+)*(?:/[a-z0-9]+(?:(?:[._]|__|-+)[a-z0-9]+)*)*" +
        @"(?::[a-zA-Z0-9_][a-zA-Z0-9._-]{0,127})?" +
        @"(?:@sha256:[a-f0-9]{64})?$")]
    private static partial Regex ImageReferenceRegex();
}
