using Bunit;
using Datahub.Application.Services.Achievements;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Model.Users;
using Datahub.Portal.Components.User;
using Datahub.SpecflowTests.Utils;
using FluentAssertions;
using GcdsWrapper.Blazor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using NSubstitute;
using Reqnroll;
using Toolbelt.Blazor.Globalization;

namespace Datahub.SpecflowTests.Steps.Home;

[Binding]
public sealed class UserCardGcdsComponentsSteps(ScenarioContext scenarioContext) : BunitTestSteps
{
    private const string ComponentContextKey = "userCardComponent";
    private const string ShowOptionalTextContextKey = "showOptionalUserCardText";

    [Given("a user card displays email and last login")]
    public void GivenAUserCardDisplaysEmailAndLastLogin() =>
        scenarioContext[ShowOptionalTextContextKey] = true;

    [Given("a user card hides email and last login")]
    public void GivenAUserCardHidesEmailAndLastLogin() =>
        scenarioContext[ShowOptionalTextContextKey] = false;

    [When("the user card is rendered")]
    public void WhenTheUserCardIsRendered()
    {
        var showOptionalText = scenarioContext.Get<bool>(ShowOptionalTextContextKey);
        AddRequiredServices(showOptionalText);

        var user = new PortalUser
        {
            Id = 1,
            DisplayName = "Ada Lovelace",
            Email = "ada.lovelace@example.gc.ca"
        };

        scenarioContext[ComponentContextKey] = Render<UserCard>(parameters => parameters
            .Add(component => component.ViewedUser, user)
            .Add(component => component.ShowEmail, showOptionalText)
            .Add(component => component.ShowLoginTime, showOptionalText));
    }

    [Then("the user card uses only GCDS text")]
    public void ThenTheUserCardUsesOnlyGcdsText()
    {
        GetComponent().FindComponents<GcdsText>().Should().HaveCount(3);
        GetComponent().FindComponents<MudBlazor.MudText>().Should().BeEmpty();
    }

    [Then("the user card text uses the expected sizes and zero margins")]
    public void ThenTheUserCardTextUsesTheExpectedSizesAndZeroMargins()
    {
        GetComponent().WaitForAssertion(() =>
        {
            var text = GetTextElements();
            var displayName = text.Single(element => element.TextContent.Contains("Ada Lovelace"));
            var secondaryText = text.Where(element => element.GetAttribute("text-role") == "secondary");

            text.Should().OnlyContain(element =>
                element.GetAttribute("margin-top") == "0" &&
                element.GetAttribute("margin-bottom") == "0");
            displayName.GetAttribute("size").Should().Be("body");
            secondaryText.Should().OnlyContain(element => element.GetAttribute("size") == "small");
        });
    }

    [Then("the user display name uses primary text")]
    public void ThenTheUserDisplayNameUsesPrimaryText()
    {
        var displayName = GetTextElements().Single(element => element.TextContent.Contains("Ada Lovelace"));

        displayName.GetAttribute("text-role").Should().BeNull();
        displayName.QuerySelector("strong").Should().BeNull();
    }

    [Then("the user email and last login use secondary text")]
    public void ThenTheUserEmailAndLastLoginUseSecondaryText()
    {
        GetComponent().WaitForAssertion(() =>
        {
            var secondaryText = GetTextElements()
                .Where(element => element.GetAttribute("text-role") == "secondary")
                .ToList();

            secondaryText.Should().HaveCount(2);
            secondaryText.Should().Contain(element => element.TextContent.Contains("ada.lovelace@example.gc.ca"));
            secondaryText.Should().Contain(element => element.TextContent.Contains("Last login:"));
        });
    }

    [Then("only the user display name text is rendered")]
    public void ThenOnlyTheUserDisplayNameTextIsRendered()
    {
        var text = GetTextElements();

        text.Should().ContainSingle();
        text[0].TextContent.Should().Contain("Ada Lovelace");
        text[0].GetAttribute("size").Should().Be("body");
        text[0].GetAttribute("text-role").Should().BeNull();
    }

    private void AddRequiredServices(bool showOptionalText)
    {
        ComponentFactories.AddStub<UserAvatar>();
        Services.AddSingleton(Substitute.For<IUserInformationService>());

        var telemetryService = Substitute.For<IPortalUserTelemetryService>();
        var lastLogin = showOptionalText
            ? new DateTime?(new DateTime(2026, 1, 15, 14, 30, 0, DateTimeKind.Utc))
            : null;
        telemetryService.GetUserLastLoginAsync().Returns(Task.FromResult(lastLogin));
        Services.AddSingleton(telemetryService);

        var localTimeZone = Substitute.For<ILocalTimeZone>();
        localTimeZone.GetLocalTimeZoneAsync(null).Returns(ValueTask.FromResult(TimeZoneInfo.Utc));
        Services.AddSingleton(localTimeZone);
        Services.AddSingleton(Substitute.For<ICultureService>());

        var localizer = Substitute.For<IStringLocalizer>();
        localizer[Arg.Any<string>()]
            .Returns(call => new LocalizedString(call.ArgAt<string>(0), call.ArgAt<string>(0)));
        localizer[Arg.Any<string>(), Arg.Any<object[]>()]
            .Returns(call =>
            {
                var name = call.ArgAt<string>(0);
                return new LocalizedString(name, string.Format(name, call.ArgAt<object[]>(1)));
            });
        Services.AddSingleton(localizer);
    }

    private IRenderedComponent<UserCard> GetComponent() =>
        scenarioContext.Get<IRenderedComponent<UserCard>>(ComponentContextKey);

    private IReadOnlyList<AngleSharp.Dom.IElement> GetTextElements() =>
        GetComponent().FindAll("gcds-text");
}
