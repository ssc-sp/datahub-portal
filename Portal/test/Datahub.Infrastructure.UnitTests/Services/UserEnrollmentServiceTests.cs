using System.Net;
using Datahub.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace Datahub.Infrastructure.UnitTests.Services;

using static Testing;

public class UserEnrollmentServiceTests
{
    [Test]
    public async Task UserCanEnrollWithDataHubTest()
    {
        SetDatahubGraphInviteFunctionUrl("http://localhost");
        
        var mockHandler = new Mock<HttpMessageHandler>();
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage()
            {
                StatusCode = HttpStatusCode.OK,
                Content = ExpectedDatahubPortalInviteResponse()
            })
            .Verifiable();

        var httpClientFactory = new Mock<IHttpClientFactory>();

        httpClientFactory.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(
            () => new HttpClient(mockHandler.Object));

        var userEnrollmentService = new UserEnrollmentService(Mock.Of<ILogger<UserEnrollmentService>>(), 
            httpClientFactory.Object, _datahubPortalConfiguration, null);

        var result = await userEnrollmentService.SendUserDatahubPortalInvite(TestUserEmail, default);

        Assert.That(result, Is.Not.Null.And.Not.Empty);
        Assert.That(result, Is.EqualTo(TestUserGraphGuid));
    }

    [Test]
    public async Task UserCanEnrollWithWhitelistedEmail()
    {
        string[] whiteList = [".gov.au", ".gov.uk"]; 
        SetDatahubGraphInviteFunctionUrl("http://localhost");
        SetAllowedUserEmailDomains(whiteList);
        
        
        var mockHandler = new Mock<HttpMessageHandler>();
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage()
            {
                StatusCode = HttpStatusCode.OK,
                Content = ExpectedDatahubPortalInviteResponse()
            })
            .Verifiable();

        var httpClientFactory = new Mock<IHttpClientFactory>();

        httpClientFactory.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(
            () => new HttpClient(mockHandler.Object));

        var userEnrollmentService = new UserEnrollmentService(Mock.Of<ILogger<UserEnrollmentService>>(), 
            httpClientFactory.Object, _datahubPortalConfiguration, null);

        var result = await userEnrollmentService.SendUserDatahubPortalInvite(GuestUserEmail, default);

        Assert.That(result, Is.Not.Null.And.Not.Empty);
        Assert.That(result, Is.EqualTo(TestUserGraphGuid));
    }

    [Test]
    [TestCase("fake@email.com")]
    [TestCase("fake@canada.com")]
    [TestCase("fake@gc.canada.ca")]
    public async Task UserCanNotEnrollWithoutAGovernmentEmailTest(string? email)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _userEnrollmentService.SendUserDatahubPortalInvite(email, default);
        });        
    }

    [TestCase(HttpStatusCode.OK, "", "empty response")]
    [TestCase(HttpStatusCode.NoContent, " ", "empty response")]
    [TestCase(HttpStatusCode.OK, "{", "malformed JSON")]
    [TestCase(HttpStatusCode.OK, "{}", "data.id")]
    [TestCase(HttpStatusCode.OK, "{\"data\":{\"id\":2}}", "data.id")]
    [TestCase(HttpStatusCode.BadRequest, "private response", "400")]
    [TestCase(HttpStatusCode.BadGateway, "private response", "502")]
    public async Task FailedInviteIsReportedWithoutReplayingPost(HttpStatusCode status, string body, string expected)
    {
        var handler = new Mock<HttpMessageHandler>();
        var service = CreateInviteService(handler, status, body);

        var error = await Assert.CatchAsync(() => service.SendUserDatahubPortalInvite(TestUserEmail, null));
        Assert.That(error?.Message, Does.Contain(expected).And.Not.Contain("secret-key").And.Not.Contain("private response"));
        handler.Protected().Verify("SendAsync", Times.Once(), ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
    }

    [TestCase("{\"Value\":{\"data\":{\"id\":\"user-id\"}}}")]
    [TestCase("{\"data\":{\"id\":\"user-id\"}}")]
    public async Task CanParseResponseJsonProperly(string body)
    {
        var service = CreateInviteService(new Mock<HttpMessageHandler>(), HttpStatusCode.OK, body);
        Assert.That(await service.SendUserDatahubPortalInvite(TestUserEmail, null), Is.EqualTo("user-id"));
    }

    private static UserEnrollmentService CreateInviteService(Mock<HttpMessageHandler> handler, HttpStatusCode status, string body)
    {
        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(status) { Content = new StringContent(body) });
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(x => x.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(handler.Object, false));
        var configuration = new Datahub.Application.Configuration.DatahubPortalConfiguration
        {
            DatahubGraphInviteFunctionUrl = "https://localhost/api/CreateGraphUser?code=secret-key"
        };
        return new UserEnrollmentService(Mock.Of<ILogger<UserEnrollmentService>>(), factory.Object, configuration, null);
    }
}
