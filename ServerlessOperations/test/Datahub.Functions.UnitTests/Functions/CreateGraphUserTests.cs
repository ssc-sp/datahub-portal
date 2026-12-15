using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Datahub.Application.Services.Notification;
using Datahub.Application.Services.UserManagement;
using FluentAssertions;
using MassTransit;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Datahub.Functions.UnitTests.Functions
{
    [TestFixture]
    public class CreateGraphUserTests
    {
        private IConfiguration _config = Substitute.For<IConfiguration>();
        private AzureConfig _azureConfig;
        private IMSGraphService _azureManagementService;
        private ISendEndpointProvider _sendEndpointProvider;
        private IGCNotifyService _gcNotifyService;
        private CreateGraphUser _function; 

        [SetUp]
        public void Setup()
        {
            // The function uses the configuration to get the SP_GROUP_ID, which is required for the invitation.
            var loggerFactory = Substitute.For<ILoggerFactory>(); 
            var httpClientFactory = Substitute.For<IHttpClientFactory>();
            var httpClient = new HttpClient();

            httpClientFactory.CreateClient(Arg.Any<string>()).Returns(httpClient);

            _azureConfig = new AzureConfig(_config);
            _gcNotifyService = Substitute.For<IGCNotifyService>();

            _sendEndpointProvider = Substitute.For<ISendEndpointProvider>();
            
            var _mockGraphClient = TestHelper.MockGraphServiceClient();
            _azureManagementService = Substitute.For<IMSGraphService>(); 
            _azureManagementService.GetAuthenticatedClient().Returns(_mockGraphClient);
            _function = new CreateGraphUser(loggerFactory, _azureConfig, _azureManagementService, _sendEndpointProvider, _gcNotifyService);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("{")]
        [TestCase("null")]
        [TestCase("{\"email\":\"invalid\"}")]
        public async Task InvalidRequestReturnsBadRequestBeforeContactingGraph(string body)
        {
            var result = await _function.RunAsync(TestHelper.CreateHttpRequestData(body));

            result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await ReadBody(result))["error"].Should().NotBeNull();
            await _azureManagementService.DidNotReceive().GetAuthenticatedClient();
        }

        [TestCase("true", "00000000-0000-0000-0000-000000000000", 0)]
        [TestCase("false", "mockUser", 1)]
        public async Task SuccessfulInviteWritesJsonWithUserId(string mockInvite, string expectedId, int notifications)
        {
            _config["SP_GROUP_ID"].Returns("testGroup");
            var body = JsonSerializer.Serialize(new { email = "user@example.com", mockInvite, inviter = "datahub" });
            var result = await _function.RunAsync(TestHelper.CreateHttpRequestData(body));

            result.StatusCode.Should().Be(HttpStatusCode.OK);
            var response = await ReadBody(result);
            response["data"]["id"].ToString().Should().Be(expectedId);
            response["data"]["email"].ToString().Should().Be("user@example.com");
            response["message"].ToString().Should().Contain("testGroup");
            await _gcNotifyService.Received(notifications).SendAccountCreatedNotification("user@example.com");
        }

        [Test]
        public async Task MissingInvitedUserIdStopsBeforeNotification()
        {
            _azureManagementService.GetAuthenticatedClient().Returns(TestHelper.MockGraphServiceClient(null));
            var result = await _function.RunAsync(TestHelper.CreateHttpRequestData("{\"email\":\"user@example.com\"}"));

            result.StatusCode.Should().Be(HttpStatusCode.BadGateway);
            (await ReadBody(result))["error"].ToString().Should().Contain("invited user ID");
            await _gcNotifyService.DidNotReceive().SendAccountCreatedNotification(Arg.Any<string>());
        }

        [TestCase(true, "Graph invitation")]
        [TestCase(false, "account notification")]
        public async Task DependencyFailureIdentifiesStageWithoutLeakingDetails(bool graphFailure, string stage)
        {
            var failure = new InvalidOperationException("sensitive details");
            if (graphFailure)
            {
                _azureManagementService.GetAuthenticatedClient().Returns(Task.FromException<Microsoft.Graph.GraphServiceClient>(failure));
            }
            else
            {
                _gcNotifyService.SendAccountCreatedNotification(Arg.Any<string>()).Returns(Task.FromException(failure));
            }

            var result = await _function.RunAsync(TestHelper.CreateHttpRequestData("{\"email\":\"user@example.com\"}"));

            result.StatusCode.Should().Be(HttpStatusCode.BadGateway);
            (await ReadBody(result))["error"].ToString().Should().Be($"Failed during {stage}.");
            await _gcNotifyService.Received(graphFailure ? 0 : 1).SendAccountCreatedNotification(Arg.Any<string>());
        }

        private static async Task<JsonNode> ReadBody(HttpResponseData result)
        {
            result.Body.Position = 0;
            return await JsonNode.ParseAsync(result.Body);
        }
    }
}
