using System.Net;
using System.Text.Json;
using Datahub.Application.Services.Notification;
using Datahub.Application.Services.UserManagement;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using static System.Guid;

namespace Datahub.Functions;

public class CreateGraphUser(
    ILoggerFactory loggerFactory,
    AzureConfig configuration,
    IMSGraphService graphService,
    ISendEndpointProvider sendEndpointProvider,
    IGCNotifyService notifyService)
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<CreateGraphUser>();

    [Function("CreateGraphUser")]
    public async Task<HttpResponseData> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
        HttpRequestData req)
    {
        CreateUserRequest? data;
        try
        {
            data = await JsonSerializer.DeserializeAsync<CreateUserRequest>(req.Body);
        }
        catch (JsonException)
        {
            _logger.LogWarning("CreateGraphUser received an empty or malformed request body");
            return await Respond(req, HttpStatusCode.BadRequest, new { error = "Expected a JSON invitation request." });
        }

        var userEmail = data?.email;
        if (string.IsNullOrWhiteSpace(userEmail) || !userEmail.Contains('@'))
        {
            return await Respond(req, HttpStatusCode.BadRequest, new { error = "Please pass a valid email address in the request body" });
        }

        var stage = "Graph invitation";
        try
        {
            if (data!.mockInvite == "true")
            {
                return await Respond(req, HttpStatusCode.OK, new
                {
                    message = $"Successfully FAKE invited {userEmail} and added to group {configuration.ServicePrincipalGroupID}",
                    data = new { email = userEmail, id = Empty.ToString() }
                });
            }

            var graphClient = await graphService.GetAuthenticatedClient();
            var result = await SendInvitation(userEmail, graphClient);
            var id = result?.InvitedUser?.Id;
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogError("Graph returned an invitation without an invited user ID");
                return await Respond(req, HttpStatusCode.BadGateway, new { error = "Graph did not return an invited user ID." });
            }

            var message = $"Successfully invited {userEmail}";
            var groupId = configuration.ServicePrincipalGroupID;
            if (!string.IsNullOrWhiteSpace(groupId))
            {
                stage = "group membership";
                await AddToGroup(id, groupId, graphClient, _logger);
                message += $" and added to group {groupId}";
            }

            stage = "account notification";
            await notifyService.SendAccountCreatedNotification(userEmail);

            return await Respond(req, HttpStatusCode.OK, new
            {
                message,
                data = new { email = userEmail, id }
            });
        }
        catch (Exception e)
        {
            _logger.LogError(e, "CreateGraphUser failed during {Stage}", stage);
            if (e.Message.Contains("blocked from signing in"))
            {
                await SendFailureEmail(e.Message);
                throw;
            }

            return await Respond(req, HttpStatusCode.BadGateway, new { error = $"Failed during {stage}." });
        }
    }

    private static async Task<HttpResponseData> Respond(HttpRequestData request, HttpStatusCode status, object body)
    {
        var response = request.CreateResponse(status);
        await response.WriteAsJsonAsync(body);
        response.StatusCode = status;
        return response;
    }

    [Function("AddUserToGroup")]
    public async Task<IActionResult> AddUserToGroup(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)]
        HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request");

        var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonSerializer.Deserialize<AddUserToGroupRequest>(requestBody);
        try
        {
            ValidateAddUserRequest(data);
            var graphClient = await graphService.GetAuthenticatedClient();
            var groupId = configuration.ServicePrincipalGroupID;

            await AddToGroup(data.userId, groupId!, graphClient, _logger);
            return new OkResult();
        }
        catch (ArgumentException e)
        {
            _logger.LogError(e, $"Error validating adding request: {e.Message},\n Trace: {e.StackTrace}");
            return new BadRequestObjectResult("Please pass a valid user ID in the request body");
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error adding user to group: {e.Message},\n Trace: {e.StackTrace}");
            return new BadRequestResult();
        }
    }

    private async Task AddToGroup(string userId, string groupId, GraphServiceClient graphClient, ILogger log)
    {
        if (userId == "mockUser") return;
        var group = await graphClient.Groups[groupId].Members.GetAsync();
        var exists = group?.Value?.Any(m => m.Id == userId) ?? false;
        if (!exists)
        {
            var requestBody = new Microsoft.Graph.Models.ReferenceCreate
            {
                OdataId = $"https://graph.microsoft.com/v1.0/directoryObjects/{userId}",
            };
            await graphClient.Groups[$"{groupId}"].Members.Ref.PostAsync(requestBody);
            log.LogInformation("Added user {UserID} to group {GroupID}", userId, groupId);
        }
        else
        {
            log.LogInformation("User {UserID} already exists in group {GroupID}", userId, groupId);
        }


        var userDirectoryObject = new DirectoryObject
        {
            Id = userId
        };
    }

    private async Task<Invitation?> SendInvitation(string userEmail, GraphServiceClient graphClient)
    {
        var invitation = new Invitation
        {
            InvitedUserEmailAddress = userEmail,
            InviteRedirectUrl = configuration.PortalUrl,
            SendInvitationMessage = false
        };

        var result = await graphClient.Invitations
            .PostAsync(invitation);
        return result;
    }

    private async Task SendFailureEmail(string message)
    {
        await notifyService.SendDataHubErrorNotification(message, configuration.Email.AdminEmail);
    }

    record CreateUserRequest(string email, string mockInvite, string inviter);

    record AddUserToGroupRequest(string userId);

    private void ValidateAddUserRequest(AddUserToGroupRequest data)
    {
        if (!TryParse(data.userId, out var userId) || userId == Empty) throw new ArgumentException("Invalid user ID");
    }
}
