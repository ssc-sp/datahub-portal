using Azure.Storage.Blobs;
using Datahub.Application.Configuration;
using Datahub.Application.Services.Notification;
using Datahub.Application.Services.Security;
using Datahub.Shared.Clients;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace Datahub.Infrastructure.Services.Notification;


public class GCNotifyService : IGCNotifyService
{
    private const string SuccessfulScanTemplateName = "successful-scan";
    private readonly IKeyVaultCoreService _keyVaultService;
    private readonly ILogger<GCNotifyService> _logger;
    private readonly IAzureConfiguration _configuration;
    private readonly string _mappingsJson;

    public GCNotifyService(
        IKeyVaultCoreService keyVaultService,
        ILoggerFactory loggerFactory,
        IAzureConfiguration systemConfiguration)
    {
        _keyVaultService = keyVaultService ?? throw new ArgumentNullException(nameof(keyVaultService));
        _logger = loggerFactory.CreateLogger<GCNotifyService>();
        _configuration = systemConfiguration ?? throw new ArgumentNullException(nameof(systemConfiguration));

        if (_configuration.MediaStorageConnectionString is null)
        {
            _logger.LogError("Initialization failed: Media.StorageConnectionString is null (no token available).");
            throw new UnauthorizedAccessException("No token available");
        }

        _logger.LogInformation("Initializing GCNotifyService and loading template mappings from blob storage.");
        _mappingsJson = GetTemplateMappings();
        _logger.LogInformation("GCNotifyService initialized successfully. Templates loaded: {TemplateCount}", SafeCountMappings(_mappingsJson));
    }

    public string GetTemplateMappings()
    {
        _logger.LogDebug("Retrieving GC Notify template mappings from blob storage.");
        var blobClient = new BlobServiceClient(_configuration.MediaStorageConnectionString)
            .GetBlobContainerClient("docs")
            .GetBlobClient("gcnotify-mappings.json");

        try
        {
            if (blobClient.Exists())
            {
                var response = blobClient.DownloadContent();
                var json = response.Value.Content.ToString();
                _logger.LogInformation("Template mappings blob found. Length={Length} chars.", json.Length);
                return json;
            }

            _logger.LogWarning("Template mappings blob not found. Falling back to empty mappings.");
            return "{}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve template mappings. Returning empty mappings.");
            return "{}";
        }
    }

    public async Task SendNotification(string postDataJson)
    {
        _logger.LogDebug("Preparing to send GC Notify request. Payload length={Length}", postDataJson?.Length);

        const string endpoint = "https://api.notification.canada.ca/v2/notifications/email";

        try
        {
            var apikey = await _keyVaultService.GetSecret("gc-notify-api-key");
            if (string.IsNullOrWhiteSpace(apikey))
            {
                _logger.LogError("GC Notify API key is null or empty.");
                throw new InvalidOperationException("API key not available.");
            }

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"ApiKey-v1 {apikey}");

            using var content = new StringContent(postDataJson, Encoding.UTF8, "application/json");
            _logger.LogInformation("Sending GC Notify request to {Endpoint}", endpoint);

            var response = await client.PostAsync(endpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("GC Notify request failed. Status={StatusCode}, Body={Error}", response.StatusCode, Truncate(errorContent, 2000));
                throw new Exception($"Failed to send notification: {response.StatusCode} - {errorContent}");
            }

            _logger.LogInformation("GC Notify request succeeded. Status={StatusCode}", response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while sending GC Notify notification.");
            throw;
        }
    }

    public async Task SendAccountCreatedNotification(string email)
    {
        using var _ = _logger.BeginScope("AccountCreatedNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing account created notification.");

        await SendTemplatedNotification(email, "user-invited");
    }

    public async Task SendAccountDeletionNoticeNotification(string email, string daysSince, string daysUntil)
    {
        using var _ = _logger.BeginScope("AccountDeletionNotice {Email}", MaskEmail(email));
        _logger.LogInformation("Composing account deletion notice. daysSince={DaysSince}, daysUntil={DaysUntil}", daysSince, daysUntil);

        await SendTemplatedNotification(email, "user-delete-notice", new { daysSince, daysUntil });
    }

    public async Task SendAccountLockingNoticeNotification(string email, string daysSince, string daysUntil)
    {
        using var _ = _logger.BeginScope("AccountLockingNotice {Email}", MaskEmail(email));
        _logger.LogInformation("Composing account locking notice. daysSince={DaysSince}, daysUntil={DaysUntil}", daysSince, daysUntil);

        await SendTemplatedNotification(email, "user-lock-notice", new { daysSince, daysUntil });
    }

    public async Task SendWorkspaceCostNotification(string email, string perc, string acro)
    {
        using var _ = _logger.BeginScope("WorkspaceCostNotification {Email}", email);
        _logger.LogInformation("Composing workspace cost notification. perc={Perc}, acro={Acro}", perc, acro);

        await SendTemplatedNotification(email, "cost-alert", new { perc, acro });
    }

    public async Task SendWorkspaceInactiveNotification(string email, string daysSinceLastLogin)
    {
        using var _ = _logger.BeginScope("WorkspaceInactiveNotification {Email}", email);
        _logger.LogInformation("Composing workspace inactive notification. daysSinceLastLogin={daysSinceLastLogin}", daysSinceLastLogin);
        await SendTemplatedNotification(email, "workspace-inactive", new { daysSinceLastLogin });
    }

    public async Task SendDataHubErrorNotification(string errorMessage, string email = "datasolutions-solutiondedonnees@ssc-spc.gc.ca")
    {
        using var _ = _logger.BeginScope("DataHubErrorNotification {Email}", MaskEmail(email));
        _logger.LogWarning("Composing DataHub error notification. ErrorMessageHash={Hash}", errorMessage?.GetHashCode());

        await SendTemplatedNotification(email, "error", new { errorMessage });
    }

    public async Task SendDatahubResourceDeletedNotification(string email, string resource, string resource_fr, string acro)
    {
        using var _ = _logger.BeginScope("ResourceDeletedNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing resource deleted notification. resource={Resource} acro={Acro}", resource, acro);

        await SendTemplatedNotification(email, "resource-deleted", new { resource, resource_fr, acro });
    }

    public async Task SendWelcomePackageNotification(string email)
    {
        using var _ = _logger.BeginScope("WelcomePackageNotification");
        _logger.LogInformation("Composing welcome package notification.");

        await SendTemplatedNotification(email, "welcome-package");
    }

    public async Task SendExternalUserInviteNotification(string email, string externalUserName, string workspace, string inviterName, string invitationURL_en, string invitationURL_fr)
    {
        using var _ = _logger.BeginScope("ExternalUserInviteNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing external user invite notification. externalUserName={ExternalUserName}, workspace={Workspace}, inviterName={InviterName}", externalUserName, workspace, inviterName);
        await SendTemplatedNotification(
            email,
            "user-invited-external",
            new { externalUserName, workspace, inviterName, invitationURL_en, invitationURL_fr });
    }

    public async Task SendBugReportNotification(string id, string title, string body, string email = "datasolutions-solutiondedonnees@ssc-spc.gc.ca")
    {
        using var _ = _logger.BeginScope("BugReportNotification ID={Id}", id);
        _logger.LogInformation("Composing bug report notification. title={Title}", title);
        await SendTemplatedNotification(email, "bug-report", new { id, title, body });
    }

    public async Task SendInfectedFileNotification(string email, string fileName, string workspace, string date)
    {
        using var _ = _logger.BeginScope("InfectedFileNotification {Email}", email);
        _logger.LogInformation("Composing infected file notification. fileName={FileName}, workspace={Workspace}, date={Date}", fileName, workspace, date);
        await SendTemplatedNotification(email, "virus-upload-detected", new { fileName, workspace, date });
    }

    public async Task SendUserAccessRegrantedNotification(string email, string userName, string workspace, string unlockedBy)
    {
        using var _ = _logger.BeginScope("UserAccessRegrantedNotification {Email}", email);
        _logger.LogInformation("Composing user access regranted notification. workspace={Workspace}, unlockedBy={UnlockedBy}", workspace, unlockedBy);
        await SendTemplatedNotification(email, "user-access-regranted", new { userName, workspace, unlockedBy });
    }

    public async Task SendExternalUserInviteExpiredNotification(string email, string name, string workspace)
    {
        using var _ = _logger.BeginScope("ExternalUserInviteExpiredNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing external user invite expired notification. workspace={Workspace}", workspace);
        await SendTemplatedNotification(email, "user-invite-external-expired", new { name, workspace });
    }

    public async Task SendUserAccountExpiringNotification(string email, string name, string workspace, string date)
    {
        using var _ = _logger.BeginScope("UserAccountExpiringNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing user account expiring notification. workspace={Workspace}, date={Date}", workspace, date);
        await SendTemplatedNotification(email, "user-account-expiring", new { name, workspace, date });
    }

    public async Task SendUserRemovedFromWorkspaceNotification(string email, string name, string workspace)
    {
        using var _ = _logger.BeginScope("UserRemovedFromWorkspaceNotification {Email}", MaskEmail(email));
        _logger.LogInformation("Composing user removed from workspace notification. workspace={Workspace}", workspace);
        await SendTemplatedNotification(email, "user-removed-from-workspace", new { name, workspace });
    }

    public string GetTemplateId(string templateName, string mappingsJson)
    {
        _logger.LogDebug("Resolving template id for templateName={TemplateName}", templateName);
        return ResolveTemplateId(templateName, mappingsJson);
    }

    internal static string ResolveTemplateId(string templateName, string mappingsJson)
    {
        if (string.IsNullOrWhiteSpace(mappingsJson))
        {
            throw new InvalidOperationException("GC Notify template mappings in docs/gcnotify-mappings.json are empty.");
        }

        try
        {
            var mappings = JsonSerializer.Deserialize<Dictionary<string, string>>(mappingsJson);
            if (mappings != null && mappings.TryGetValue(templateName, out var templateId) &&
                !string.IsNullOrWhiteSpace(templateId))
            {
                return templateId;
            }

            throw new KeyNotFoundException($"Template '{templateName}' is missing or empty in docs/gcnotify-mappings.json.");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Invalid GC Notify template mappings in docs/gcnotify-mappings.json.", ex);
        }
    }

    public async Task<bool> CheckHealthAsync()
    {
        _logger.LogInformation("Performing GC Notify health check using simulate-delivered address.");
        try
        {
            //https://documentation.notification.canada.ca/en/testing.html#smoke-testing
            // This will send a notification to one of the test emails
            await SendAccountCreatedNotification("simulate-delivered@notification.canada.ca");
            _logger.LogInformation("Health check succeeded.");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GC Notify health check failed.");
            return false;
        }
    }

    private async Task SendTemplatedNotification(string email, string templateName, object? personalisation = null)
    {
        var templateId = GetTemplateId(templateName, _mappingsJson);
        var postData = personalisation is null
            ? new { email_address = email, template_id = templateId }
            : (object)new { email_address = email, template_id = templateId, personalisation };

        _logger.LogDebug("Dispatching notification with template {TemplateId}", templateId);
        string postDataJson = JsonSerializer.Serialize(postData);
        await SendNotification(postDataJson);
    }

    private static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return "<null>";
        var at = email.IndexOf('@');
        if (at <= 1) return "***" + email[(at >= 0 ? at : email.Length)..];
        return email[0] + "***" + email[(at - 1)..];
    }

    private static int SafeCountMappings(string json)
    {
        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            return dict?.Count ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    private static string Truncate(string value, int max) =>
        string.IsNullOrEmpty(value) ? value : (value.Length <= max ? value : value.Substring(0, max) + "...(truncated)");

}
