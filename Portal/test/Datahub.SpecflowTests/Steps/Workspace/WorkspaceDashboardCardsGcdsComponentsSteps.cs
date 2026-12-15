using Bunit;
using Datahub.Application.Configuration;
using Datahub.Application.Services;
using Datahub.Application.Services.Publishing;
using Datahub.Application.Services.ReverseProxy;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Components;
using Datahub.Core.Components.Buttons;
using Datahub.Core.Data;
using Datahub.Core.Model.Projects;
using Datahub.Core.Model.Users;
using Datahub.Portal.Components.Buttons;
using Datahub.Portal.Components;
using Datahub.Portal.Components.User;
using Datahub.Portal.Layout;
using Datahub.Portal.Pages;
using Datahub.Portal.Pages.Workspace.Dashboard;
using Datahub.SpecflowTests.Utils;
using Datahub.Shared;
using FluentAssertions;
using GcdsWrapper.Blazor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MudBlazor;
using MudBlazor.Services;
using NSubstitute;
using Reqnroll;

namespace Datahub.SpecflowTests.Steps.Workspace;

[Binding]
public sealed class WorkspaceDashboardCardsGcdsComponentsSteps : BunitTestSteps
{
    private const string WorkspaceAcronym = "TEST";

    private IRenderedComponent<AppServiceCard>? _appServiceCard;
    private IRenderedComponent<DatabricksCard>? _databricksCard;
    private IRenderedComponent<PostgreSQLCard>? _postgresCard;
    private IRenderedComponent<StorageCard>? _storageCard;
    private IRenderedComponent<WorkspaceVersionCard>? _currentVersionCard;
    private IRenderedComponent<WorkspaceVersionCard>? _outdatedVersionCard;
    private IRenderedComponent<WorkspaceVersionCard>? _unknownVersionCard;
    private IRenderedComponent<WorkspaceUserCardList>? _workspaceUserCardList;
    private IDialogService? _dialogService;
    private bool _publishingEnabled;
    private bool _publishingBlocked;

    [Given("workspace publishing is enabled and blocked")]
    public void GivenWorkspacePublishingIsEnabledAndBlocked()
    {
        _publishingEnabled = true;
        _publishingBlocked = true;
    }

    [When("completed workspace resource cards are rendered")]
    public void WhenCompletedWorkspaceResourceCardsAreRendered()
    {
        AddRequiredServices();
        RenderResourceCards(TerraformStatus.Completed);
    }

    [When("provisioning workspace resource cards are rendered")]
    public void WhenProvisioningWorkspaceResourceCardsAreRendered()
    {
        AddRequiredServices();
        RenderResourceCards(TerraformStatus.InProgress);
    }

    [When("the completed storage card is rendered")]
    public void WhenTheCompletedStorageCardIsRendered()
    {
        AddRequiredServices();
        _storageCard = RenderStorageCard(CreateResource(TerraformStatus.Completed));
    }

    [When("the blocked publishing action is selected")]
    public async Task WhenTheBlockedPublishingActionIsSelected()
    {
        var action = _storageCard!.FindComponents<GcdsButton>()
            .Single(button => button.Instance.Type == GcdsButtonType.Button);

        await _storageCard.InvokeAsync(() => action.Instance.OnClick.InvokeAsync());
    }

    [When("current outdated and unknown workspace version cards are rendered")]
    public void WhenCurrentOutdatedAndUnknownWorkspaceVersionCardsAreRendered()
    {
        AddRequiredServices();
        _currentVersionCard = RenderVersionCard("v2.0.0", "v2.0.0");
        _outdatedVersionCard = RenderVersionCard("v1.0.0", "v2.0.0");
        _unknownVersionCard = RenderVersionCard("v1.0.0", string.Empty);
    }

    [When("the workspace user list is rendered")]
    public void WhenTheWorkspaceUserListIsRendered()
    {
        AddRequiredServices();

        var members = new List<UserRoleLinks>
        {
            CreateMember(Project_Role.RoleNames.WorkspaceLead),
            CreateMember(Project_Role.RoleNames.Admin),
            CreateMember(Project_Role.RoleNames.Collaborator)
        };
        var projectUserManagementService = Substitute.For<IProjectUserManagementService>();
        projectUserManagementService.GetProjectUsersAsync(WorkspaceAcronym).Returns(members);
        Services.AddSingleton(projectUserManagementService);
        ComponentFactories.AddStub<UserCard>();

        _workspaceUserCardList = Render<WorkspaceUserCardList>(parameters => parameters
            .Add(component => component.ProjectAcronym, WorkspaceAcronym));
    }

    [Then("each resource card uses GCDS headings and text")]
    public void ThenEachResourceCardUsesGcdsHeadingsAndText()
    {
        AssertGcdsContent(
            _appServiceCard!.FindComponents<GcdsHeading>(),
            _appServiceCard.FindComponents<GcdsText>(),
            _appServiceCard.FindComponents<MudText>());
        AssertGcdsContent(
            _databricksCard!.FindComponents<GcdsHeading>(),
            _databricksCard.FindComponents<GcdsText>(),
            _databricksCard.FindComponents<MudText>());
        AssertGcdsContent(
            _postgresCard!.FindComponents<GcdsHeading>(),
            _postgresCard.FindComponents<GcdsText>(),
            _postgresCard.FindComponents<MudText>());
        AssertGcdsContent(
            _storageCard!.FindComponents<GcdsHeading>(),
            _storageCard.FindComponents<GcdsText>(),
            _storageCard.FindComponents<MudText>());
    }

    [Then("each resource card uses GCDS action buttons")]
    public void ThenEachResourceCardUsesGcdsActionButtons()
    {
        AssertLinkButtons(
            _appServiceCard!.FindComponents<GcdsButton>(),
            _appServiceCard.FindComponents<DHButton>(),
            2);
        AssertLinkButtons(
            _databricksCard!.FindComponents<GcdsButton>(),
            _databricksCard.FindComponents<DHButton>(),
            1);
        AssertLinkButtons(
            _postgresCard!.FindComponents<GcdsButton>(),
            _postgresCard.FindComponents<DHButton>(),
            1);
        AssertLinkButtons(
            _storageCard!.FindComponents<GcdsButton>(),
            _storageCard.FindComponents<DHButton>(),
            1);
    }

    [Then("the resource card action destinations are preserved")]
    public void ThenTheResourceCardActionDestinationsArePreserved()
    {
        _appServiceCard!.FindComponents<GcdsButton>()
            .Select(button => button.Instance.Href)
            .Should().BeEquivalentTo(
                PageRoutes.WorkspaceWebAppShare.Replace("{WorkspaceAcronymParam}", WorkspaceAcronym),
                $"/{PageRoutes.WorkspacePrefix}/{WorkspaceAcronym}/web-app");

        var databricks = _databricksCard!.FindComponent<GcdsButton>().Instance;
        databricks.Href.Should().Contain("adb-1234.5.azuredatabricks.net");
        databricks.Target.Should().Be("_blank");

        _postgresCard!.FindComponent<GcdsButton>().Instance.Href
            .Should().Be(PageRoutes.WorkspacePostgresDefault.Replace("{WorkspaceAcronymParam}", WorkspaceAcronym));
        _storageCard!.FindComponent<GcdsButton>().Instance.Href
            .Should().Be(PageRoutes.WorkspaceStorageDefault.Replace("{WorkspaceAcronymParam}", WorkspaceAcronym));
    }

    [Then("each resource card displays the provisioning control")]
    public void ThenEachResourceCardDisplaysTheProvisioningControl()
    {
        _appServiceCard!.FindComponents<ToolBeingProvisionedButton>().Should().ContainSingle();
        _databricksCard!.FindComponents<ToolBeingProvisionedButton>().Should().ContainSingle();
        _postgresCard!.FindComponents<ToolBeingProvisionedButton>().Should().ContainSingle();
        _storageCard!.FindComponents<ToolBeingProvisionedButton>().Should().ContainSingle();
    }

    [Then("the publishing blocked dialog is displayed")]
    public void ThenThePublishingBlockedDialogIsDisplayed() =>
        _dialogService!.ReceivedCalls()
            .Count(call => call.GetMethodInfo().Name == nameof(IDialogService.ShowMessageBoxAsync))
            .Should().Be(1);

    [Then("each version card uses a GCDS notice with the version content")]
    public void ThenEachVersionCardUsesAGcdsNoticeWithTheVersionContent()
    {
        foreach (var card in VersionCards())
        {
            var notice = card.FindComponent<GcdsNotice>();
            notice.Instance.NoticeTitle.Should().Be("Workspace Version");
            notice.Instance.NoticeTitleTag.Should().Be("h3");
            card.FindComponents<GcdsText>().Should().ContainSingle();
            card.FindComponents<MudText>().Should().BeEmpty();
            card.Find("gcds-text").TextContent.Should().Contain(card.Instance.WorkspaceVersion);
        }
    }

    [Then("each version card notice role and content reflect its status")]
    public void ThenEachVersionCardNoticeRoleAndContentReflectItsStatus()
    {
        AssertVersionState(_currentVersionCard!, "success", "Workspace is up to date");
        AssertVersionState(_outdatedVersionCard!, "warning", "Version v2.0.0 is available");
        AssertVersionState(_unknownVersionCard!, "warning", "Version information");
    }

    [Then("the user list uses the GCDS heading hierarchy and screen reader text")]
    public void ThenTheUserListUsesTheGcdsHeadingHierarchyAndScreenReaderText()
    {
        var headings = _workspaceUserCardList!.FindComponents<GcdsHeading>();
        headings.Should().HaveCount(4);
        headings.Should().ContainSingle(heading => heading.Instance.Tag == "h3" && heading.Markup.Contains("Users"));
        headings.Where(heading => heading.Instance.Tag == "h4").Should().HaveCount(3);
        _workspaceUserCardList.FindComponent<GcdsSrOnly>().Markup.Should().Contain("List of workspace users");
        _workspaceUserCardList.FindComponents<MudText>().Should().BeEmpty();
    }

    [Then("the user list uses a GCDS link for viewing all users")]
    public void ThenTheUserListUsesAGcdsLinkForViewingAllUsers()
    {
        var renderedButton = _workspaceUserCardList!.FindComponent<GcdsButton>();
        var button = renderedButton.Instance;
        button.Type.Should().Be(GcdsButtonType.Link);
        button.Role.Should().Be(GcdsButtonRole.Secondary);
        button.Href.Should().Be($"{PageRoutes.WorkspacePrefix}/{WorkspaceAcronym}/{WorkspaceSidebar.SectionViews.Users}");
        renderedButton.Markup.Should().Contain("View Users");
        _workspaceUserCardList.FindComponents<DHButton>().Should().BeEmpty();
    }

    private void AddRequiredServices()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;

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

        var reverseProxy = Substitute.For<IReverseProxyConfigService>();
        reverseProxy.WebAppPrefix.Returns("web-app");
        Services.AddSingleton(reverseProxy);
        Services.AddSingleton(Substitute.For<ICultureService>());

        var configuration = new DatahubPortalConfiguration();
        configuration.CkanConfiguration.Enabled = _publishingEnabled;
        Services.AddSingleton(configuration);

        var publishingService = Substitute.For<IOpenDataPublishingService>();
        publishingService.IsPublishingBlockedForWorkspaceAsync(WorkspaceAcronym).Returns(_publishingBlocked);
        Services.AddSingleton(publishingService);

        var userInformationService = Substitute.For<IUserInformationService>();
        userInformationService.IsExternalUser().Returns(false);
        Services.AddSingleton(userInformationService);

        _dialogService = Substitute.For<IDialogService>();
        Services.AddSingleton(_dialogService);

        var authorization = this.AddAuthorization();
        authorization.SetAuthorized("Dashboard user");
        authorization.SetRoles(
            RoleConstants.TRUSTED_ENTRA_LOGIN,
            $"{WorkspaceAcronym}{RoleConstants.GUEST_SUFFIX}",
            $"{WorkspaceAcronym}{RoleConstants.COLLABORATOR_SUFFIX}",
            $"{WorkspaceAcronym}{RoleConstants.ADMIN_SUFFIX}",
            $"{WorkspaceAcronym}{RoleConstants.WEBAPP_SUFFIX}",
            $"{WorkspaceAcronym}{RoleConstants.STORAGE_SUFFIX}");
    }

    private void RenderResourceCards(string status)
    {
        var resource = CreateResource(status);
        _appServiceCard = Render<AppServiceCard>(parameters => parameters
            .Add(component => component.ProjectResource, resource)
            .Add(component => component.WorkspaceAcronym, WorkspaceAcronym));
        _databricksCard = Render<DatabricksCard>(parameters => parameters
            .Add(component => component.ProjectResource, resource)
            .Add(component => component.WorkspaceAcronym, WorkspaceAcronym)
            .Add(component => component.Project, new Datahub_Project()));
        _postgresCard = Render<PostgreSQLCard>(parameters => parameters
            .Add(component => component.ProjectResource, resource)
            .Add(component => component.WorkspaceAcronym, WorkspaceAcronym)
            .Add(component => component.Project, new Datahub_Project()));
        _storageCard = RenderStorageCard(resource);
    }

    private IRenderedComponent<StorageCard> RenderStorageCard(Project_Resources2 resource) =>
        Render<StorageCard>(parameters => parameters
            .Add(component => component.ProjectResource, resource)
            .Add(component => component.WorkspaceAcronym, WorkspaceAcronym)
            .Add(component => component.Project, new Datahub_Project()));

    private IRenderedComponent<WorkspaceVersionCard> RenderVersionCard(string workspaceVersion, string latestVersion) =>
        Render<WorkspaceVersionCard>(parameters => parameters
            .Add(component => component.ProjectAcronym, WorkspaceAcronym)
            .Add(component => component.WorkspaceVersion, workspaceVersion)
            .Add(component => component.LatestVersion, latestVersion));

    private static Project_Resources2 CreateResource(string status) => new()
    {
        ResourceType = "test-resource",
        Status = status,
        JsonContent = "{\"workspace_url\":\"adb-1234.5.azuredatabricks.net\"}"
    };

    private static UserRoleLinks CreateMember(Project_Role.RoleNames role) => new()
    {
        RoleId = (int)role,
        PortalUser = new PortalUser { Email = "member@example.com" }
    };

    private static void AssertGcdsContent(
        IReadOnlyList<IRenderedComponent<GcdsHeading>> headings,
        IReadOnlyList<IRenderedComponent<GcdsText>> text,
        IReadOnlyList<IRenderedComponent<MudText>> mudText)
    {
        headings.Should().ContainSingle();
        text.Should().ContainSingle();
        text.Should().OnlyContain(item => item.Instance.Size == "small");
        mudText.Should().BeEmpty();
    }

    private static void AssertLinkButtons(
        IReadOnlyList<IRenderedComponent<GcdsButton>> buttons,
        IReadOnlyList<IRenderedComponent<DHButton>> legacyButtons,
        int expectedCount)
    {
        buttons.Should().HaveCount(expectedCount);
        buttons.Should().OnlyContain(button => button.Instance.Type == GcdsButtonType.Link);
        buttons.Should().OnlyContain(button => button.Instance.Role == GcdsButtonRole.Secondary);
        buttons.Should().OnlyContain(button => button.Instance.Size == GcdsButtonSize.Small);
        legacyButtons.Should().BeEmpty();
    }

    private IEnumerable<IRenderedComponent<WorkspaceVersionCard>> VersionCards() =>
        [_currentVersionCard!, _outdatedVersionCard!, _unknownVersionCard!];

    private static void AssertVersionState(
        IRenderedComponent<WorkspaceVersionCard> card,
        string expectedRole,
        string expectedStatus)
    {
        card.FindComponent<GcdsNotice>().Instance.NoticeRole.Should().Be(expectedRole);
        card.FindComponent<GcdsNotice>().Markup.Should().Contain(expectedStatus);
        card.FindComponents<MudTooltip>().Should().BeEmpty();
    }
}
