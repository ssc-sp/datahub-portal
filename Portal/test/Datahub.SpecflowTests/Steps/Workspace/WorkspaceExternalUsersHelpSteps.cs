using Bunit;
using Bunit.TestDoubles;
using Datahub.Application.Services;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Data;
using Datahub.Core.Model.Context;
using Datahub.Portal.Pages.Workspace.Users;
using Datahub.SpecflowTests.Utils;
using FluentAssertions;
using GcdsWrapper.Blazor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.FeatureManagement;
using MudBlazor;
using MudBlazor.Services;
using NSubstitute;
using Reqnroll;

namespace Datahub.SpecflowTests.Steps.Workspace;

[Binding]
public sealed class WorkspaceExternalUsersHelpSteps : BunitTestSteps
{
    private const string WorkspaceAcronym = "TEST";
    private IRenderedComponent<WorkspaceExternalUsersPage> _page = null!;

    [Given("a workspace lead is on the external workspace users page")]
    public void GivenAWorkspaceLeadIsOnTheExternalWorkspaceUsersPage()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton(Substitute.For<ISnackbar>());
        Services.AddSingleton(Substitute.For<IDatahubAuditingService>());
        Services.AddSingleton(Substitute.For<IUserInformationService>());
        Services.AddSingleton(Substitute.For<IProjectUserManagementService>());

        var invitationService = Substitute.For<IExternalUserInvitationService>();
        invitationService.CanInviteExternalUsers(WorkspaceAcronym).Returns(true);
        Services.AddSingleton(invitationService);

        var cultureService = Substitute.For<ICultureService>();
        cultureService.Culture.Returns(ICultureService.English);
        Services.AddSingleton(cultureService);

        var featureManager = Substitute.For<IFeatureManagerSnapshot>();
        featureManager.IsEnabledAsync(Arg.Any<string>()).Returns(true);
        Services.AddSingleton(featureManager);

        var localizer = Substitute.For<IStringLocalizer>();
        localizer[Arg.Any<string>()].Returns(call =>
        {
            var key = call.Arg<string>();
            return new LocalizedString(key, key);
        });
        Services.AddSingleton(localizer);

        var options = new DbContextOptionsBuilder<DatahubProjectDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        Services.AddSingleton<IDbContextFactory<DatahubProjectDBContext>>(
            new SpecFlowDbContextFactory(options));

        var auth = this.AddAuthorization();
        auth.SetAuthorized("Workspace Lead");
        auth.SetRoles($"{WorkspaceAcronym}{RoleConstants.WORKSPACE_LEAD_SUFFIX}");

        _page = Render<WorkspaceExternalUsersPage>(parameters =>
            parameters.Add(p => p.WorkspaceAcronym, WorkspaceAcronym));
    }

    [Then("the external user activation guidance should be collapsed")]
    public void ThenTheExternalUserActivationGuidanceShouldBeCollapsed()
    {
        var details = _page.FindComponent<GcdsDetails>().Instance;
        details.DetailsTitle.Should().Be("How external users activate their accounts");
        details.Open.Should().NotBe(true);
    }

    [Then("the activation code guidance should explain the workspace lead's responsibility")]
    public void ThenTheActivationCodeGuidanceShouldExplainTheWorkspaceLeadsResponsibility()
    {
        _page.Markup.Should().Contain("Activation Code");
        _page.Markup.Should().Contain(
            "The workspace lead must provide this code to the external user. The external user enters it to activate their account.");
    }

    [Then("the code acceptance page guidance should explain the automatically emailed link")]
    public void ThenTheCodeAcceptancePageGuidanceShouldExplainTheAutomaticallyEmailedLink()
    {
        _page.Markup.Should().Contain("Code Acceptance Page");
        _page.Markup.Should().Contain(
            "DataHub automatically emails this link to the external user. They use the page to enter the activation code and activate their account.");
    }

    [Then("the activation guidance should explain the 24-hour deadline")]
    public void ThenTheActivationGuidanceShouldExplainThe24HourDeadline()
    {
        _page.Markup.Should().Contain("Activation deadline");
        _page.Markup.Should().Contain(
            "The external user has 24 hours to activate their account. After that, the invitation expires and they must be re-invited.");
    }
}
