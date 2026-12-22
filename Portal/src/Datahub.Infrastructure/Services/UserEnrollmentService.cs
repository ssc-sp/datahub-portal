using System.Net.Mail;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Datahub.Application.Configuration;
using Datahub.Application.Services;
using Datahub.Core.Model.Context;
using Datahub.Core.Model.Datahub;
using Datahub.Core.Model.Onboarding;
using Datahub.Shared.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Datahub.Infrastructure.Services;

public partial class UserEnrollmentService : IUserEnrollmentService
{
    private readonly ILogger<UserEnrollmentService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IAzureConfiguration _configuration;
    private readonly IDbContextFactory<DatahubProjectDBContext> _contextFactory;

    public UserEnrollmentService(
        ILogger<UserEnrollmentService> logger, 
        IHttpClientFactory httpClientFactory,
        IAzureConfiguration datahubPortalConfiguration,
        IDbContextFactory<DatahubProjectDBContext> contextFactory) 
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = datahubPortalConfiguration;
        _contextFactory = contextFactory;
    }

    public bool IsValidGcEmail(string? email)
    {
        if(email == null) return false;
        
        var url = _configuration.AllowedUserEmailDomains;

        foreach (var item in url)
        {
            if (email.ToLowerInvariant().EndsWith(item.ToLowerInvariant())) return IsValidEmail(email);
        }
        return false;
    }

    public bool IsValidEmail(string? email)
    {
        try
        {
            var address = new MailAddress(email).Address;
            return true;
        }
        catch (FormatException)
        {
        }
        return false;
    }

    public async Task<string> SendUserDatahubPortalInvite(string? registrationRequestEmail, string? inviterName)
    {
        var validGcEmail = IsValidGcEmail(registrationRequestEmail);
        if (validGcEmail == false || string.IsNullOrWhiteSpace(registrationRequestEmail))
        {
            throw new InvalidOperationException("Invalid email address. Must be a valid GC email address");
        }
        _logger.LogInformation("Sending invite");

        var payload = new Dictionary<string, JsonNode>
        {
            ["email"] = registrationRequestEmail!,
            ["inviter"] = inviterName!
        };

        var jsonBody = new JsonObject(payload!);
        var url = _configuration.GraphInviteFunctionUrl;

        using var content = new StringContent(jsonBody.ToString(), Encoding.UTF8, "application/json");
        using var client = _httpClientFactory.CreateClient();
        // A failed response can follow a successful Graph invite. Replaying the POST can send duplicate email.
        using var result = await client.PostAsync(url, content);
        result.EnsureSuccessStatusCode();

        var body = await result.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidOperationException($"CreateGraphUser returned an empty response (HTTP {(int)result.StatusCode}).");
        }

        JsonObject? response;
        try
        {
            response = JsonNode.Parse(body) as JsonObject;
        }
        catch (System.Text.Json.JsonException ex)
        {
            throw new InvalidOperationException("CreateGraphUser returned malformed JSON.", ex);
        }

        var id = ReadInvitedUserId(response) ?? ReadInvitedUserId(response?["Value"] as JsonObject);
        if (id is null)
        {
            throw new InvalidOperationException("CreateGraphUser response is missing a valid data.id.");
        }
        
        _logger.LogInformation("Invite sent and received id {Id}",  id);
        return id;
    }

    private static string? ReadInvitedUserId(JsonObject? response)
    {
        return response?["data"] is JsonObject data && data["id"] is JsonValue value &&
            value.TryGetValue<string>(out var id) && !string.IsNullOrWhiteSpace(id) ? id : null;
    }

    public async Task<string> InviteUserToGroup(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("User ID must be provided");
        }

        var payload = new Dictionary<string, JsonNode>
        {
            ["userId"] = userId,
        };

        var jsonBody = new JsonObject(payload!);
        var url = _configuration.AddUserToGroupFunctionUrl;

        var content = new StringContent(jsonBody.ToString(), Encoding.UTF8, "application/json");
        
        using var client = _httpClientFactory.CreateClient();
        var result = await client.PostAsync(url, content);
        
        // ensure the result is ok
        result.EnsureSuccessStatusCode();

        return await result.Content.ReadAsStringAsync();
    }

    public async Task SaveRegistrationDetails(string? registrationRequestEmail, string? comment)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        
        var selfRegistrationDetails = new SelfRegistrationDetails
        {
            Email = registrationRequestEmail,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };
        
        context.SelfRegistrationDetails.Add(selfRegistrationDetails);
        await context.SaveChangesAsync();
    }
}
