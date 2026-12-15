using Bunit;
using Datahub.Application.Configuration;
using Datahub.Application.Services;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Data;
using Datahub.Core.Model.Context;
using Datahub.Core.Model.Projects;
using Datahub.Core.Model.Users;
using Datahub.Metadata.Model;
using Datahub.Portal.Components.Projects;
using Datahub.Portal.Pages;
using Datahub.Portal.Pages.Home;
using Datahub.SpecflowTests.Utils;
using FluentAssertions;
using GcdsWrapper.Blazor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.FeatureManagement;
using MudBlazor;
using MudBlazor.Services;
using NSubstitute;
using Reqnroll;

namespace Datahub.SpecflowTests.Steps.Home;

[Binding]
public sealed class UserProjectsGcdsComponentsSteps(ScenarioContext scenarioContext) : BunitTestSteps
{
    private const string ComponentContextKey = "userProjectsComponent";
    private const string UserContextKey = "userProjectsUser";
    private const string ProtectedBFiltersEnabledContextKey = "protectedBFiltersEnabled";

    [Given("a user projects list contains lead and guest workspaces")]
    public void GivenAUserProjectsListContainsLeadAndGuestWorkspaces()
    {
        var user = new PortalUser
        {
            Id = 1,
            Email = "user@example.gc.ca",
            DisplayName = "Workspace User",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! }
        };

        var options = new DbContextOptionsBuilder<DatahubProjectDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var factory = new SpecFlowDbContextFactory(options);

        using var context = factory.CreateDbContext();
        var leadRole = CopyRole(Project_Role.RoleNames.WorkspaceLead);
        var guestRole = CopyRole(Project_Role.RoleNames.Guest);
        var leadWorkspace = CreateWorkspace(1, "LEAD", "Lead workspace");
        var guestWorkspace = CreateWorkspace(2, "GUEST", "Guest workspace", ClassificationType.ProtectedA);

        context.Project_Roles.AddRange(leadRole, guestRole);
        context.PortalUsers.Add(user);
        context.Projects.AddRange(leadWorkspace, guestWorkspace);
        context.UserRolesLinks.AddRange(
            CreateUserRole(1, user, leadWorkspace, leadRole),
            CreateUserRole(2, user, guestWorkspace, guestRole));
        context.SaveChanges();

        scenarioContext[UserContextKey] = user;
        Services.AddSingleton<IDbContextFactory<DatahubProjectDBContext>>(factory);
    }

    [Given("Protected B workspace filters are enabled")]
    public void GivenProtectedBWorkspaceFiltersAreEnabled() =>
        scenarioContext[ProtectedBFiltersEnabledContextKey] = true;

    [When("the user projects list is rendered")]
    public void WhenTheUserProjectsListIsRendered()
    {
        AddRequiredServices();
        var user = scenarioContext.Get<PortalUser>(UserContextKey);

        scenarioContext[ComponentContextKey] = Render<UserProjects>(parameters => parameters
            .Add(component => component.PortalUser, user));
    }

    [When("the Lead workspace filter is selected")]
    public async Task WhenTheLeadWorkspaceFilterIsSelected()
    {
        var roleFilters = GetCheckboxes("workspace-role-filters");
        await GetComponent().InvokeAsync(() => roleFilters.Instance.ValueChanged.InvokeAsync(["role-lead"]));
    }

    [When("the Protected A workspace filter is selected")]
    public async Task WhenTheProtectedAWorkspaceFilterIsSelected()
    {
        var securityFilters = GetCheckboxes("workspace-security-filters");
        await GetComponent().InvokeAsync(() =>
            securityFilters.Instance.ValueChanged.InvokeAsync(["security-protected-a"]));
    }

    [When("the workspace role filters are cleared")]
    public async Task WhenTheWorkspaceRoleFiltersAreCleared()
    {
        var roleFilters = GetCheckboxes("workspace-role-filters");
        await GetComponent().InvokeAsync(() => roleFilters.Instance.ValueChanged.InvokeAsync([]));
    }

    [Then("the user projects actions use GCDS link buttons")]
    public void ThenTheUserProjectsActionsUseGcdsLinkButtons()
    {
        var buttons = GetComponent().FindComponents<GcdsButton>();

        buttons.Should().HaveCount(2);
        buttons.Should().OnlyContain(button => button.Instance.Type == GcdsButtonType.Link);
        buttons.Should().OnlyContain(button => button.Instance.Role == GcdsButtonRole.Secondary);
        buttons.Select(button => button.Instance.Href).Should().BeEquivalentTo(
            PageRoutes.CreateWorkspace,
            PageRoutes.Explore);
    }

    [Then("the user projects labels use GCDS text")]
    public void ThenTheUserProjectsLabelsUseGcdsText()
    {
        var text = GetComponent().FindComponents<GcdsText>();

        text.Should().ContainSingle();
        text.Select(component => component.Find("gcds-text").TextContent.Trim())
            .Should().Contain("Showing all workspaces (2)");
    }

    [Then("the workspace filters use a collapsed GCDS disclosure")]
    public void ThenTheWorkspaceFiltersUseACollapsedGcdsDisclosure()
    {
        var details = GetComponent().FindComponent<GcdsDetails>();

        details.Instance.DetailsTitle.Should().Be("Filters");
        details.Instance.Open.Should().NotBe(true);
        details.Find("gcds-details").HasAttribute("open").Should().BeFalse();
    }

    [Then("the workspace role filters use GCDS checkboxes")]
    public void ThenTheWorkspaceRoleFiltersUseGcdsCheckboxes()
    {
        var roleFilters = GetCheckboxes("workspace-role-filters");

        roleFilters.Instance.Legend.Should().Be("Workspace role");
        roleFilters.Instance.Value.Should().BeEmpty();
        GetComponent().FindComponents<GcdsCheckboxes>().Should().ContainSingle();
    }

    [Then("the workspace filters do not use MudBlazor chips")]
    public void ThenTheWorkspaceFiltersDoNotUseMudBlazorChips() =>
        GetComponent().FindComponents<MudChip<string>>().Should().BeEmpty();

    [Then("role and security filters use separate GCDS checkbox groups")]
    public void ThenRoleAndSecurityFiltersUseSeparateGcdsCheckboxGroups()
    {
        GetComponent().FindComponents<GcdsCheckboxes>()
            .Select(component => component.Instance.Name)
            .Should().BeEquivalentTo("workspace-role-filters", "workspace-security-filters");

        GetCheckboxes("workspace-security-filters").Instance.Legend.Should().Be("Security level");
    }

    [Then("only the lead workspace is displayed")]
    public void ThenOnlyTheLeadWorkspaceIsDisplayed()
    {
        GetComponent().WaitForAssertion(() =>
        {
            GetComponent().FindAll("ul > li").Should().ContainSingle();
            GetCheckboxes("workspace-role-filters").Instance.Value.Should().BeEquivalentTo("role-lead");
        });
    }

    [Then("all workspaces are displayed")]
    public void ThenAllWorkspacesAreDisplayed() =>
        GetComponent().WaitForAssertion(() => GetComponent().FindAll("ul > li").Should().HaveCount(2));

    [Then("no workspaces match the filters")]
    public void ThenNoWorkspacesMatchTheFilters()
    {
        GetComponent().WaitForAssertion(() =>
        {
            GetComponent().FindAll("ul > li").Should().BeEmpty();
            GetComponent().Find("gcds-text").TextContent.Should().Contain("No workspaces match the filter");
        });
    }

    [Then("the GCDS filter summary shows 1 workspace")]
    public void ThenTheGcdsFilterSummaryShowsOneWorkspace()
    {
        GetComponent().FindComponents<GcdsText>()
            .Select(component => component.Find("gcds-text").TextContent.Trim())
            .Should().Contain(text => text.Contains("Lead") && text.EndsWith("(1)"));
    }

    [Then("the filter disclosure shows 1 selected filter")]
    public void ThenTheFilterDisclosureShowsOneSelectedFilter() =>
        GetComponent().FindComponent<GcdsDetails>().Instance.DetailsTitle.Should().Be("Filters (1 selected)");

    [Then("the filter disclosure shows 2 selected filters")]
    public void ThenTheFilterDisclosureShowsTwoSelectedFilters() =>
        GetComponent().FindComponent<GcdsDetails>().Instance.DetailsTitle.Should().Be("Filters (2 selected)");

    [Then("the filter disclosure shows no selected filters")]
    public void ThenTheFilterDisclosureShowsNoSelectedFilters()
    {
        GetComponent().FindComponent<GcdsDetails>().Instance.DetailsTitle.Should().Be("Filters");
        GetCheckboxes("workspace-role-filters").Instance.Value.Should().BeEmpty();
    }

    [Given("a user projects list contains an expired workspace role")]
    public void GivenAUserProjectsListContainsAnExpiredWorkspaceRole()
    {
        var user = new PortalUser
        {
            Id = 2,
            Email = "expired@example.gc.ca",
            DisplayName = "Expired Workspace User",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! }
        };

        var options = new DbContextOptionsBuilder<DatahubProjectDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var factory = new SpecFlowDbContextFactory(options);

        using var context = factory.CreateDbContext();
        var guestRole = CopyRole(Project_Role.RoleNames.Guest);
        var workspace = CreateWorkspace(3, "EXPIRED", "Expired workspace");

        context.Project_Roles.Add(guestRole);
        context.PortalUsers.Add(user);
        context.Projects.Add(workspace);
        context.UserRolesLinks.Add(CreateExpiredUserRole(1, user, workspace, guestRole));
        context.SaveChanges();

        scenarioContext[UserContextKey] = user;
        Services.AddSingleton<IDbContextFactory<DatahubProjectDBContext>>(factory);
    }

    [Then("expired workspaces are not displayed")]
    public void ThenExpiredWorkspacesAreNotDisplayed() =>
        GetComponent().WaitForAssertion(() => GetComponent().FindAll("ul > li").Should().BeEmpty());

    private void AddRequiredServices()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddSingleton(Substitute.For<IUserInformationService>());
        Services.AddSingleton(Substitute.For<IConfiguration>());
        Services.AddSingleton(Substitute.For<IDialogService>());
        Services.AddSingleton(new DatahubPortalConfiguration());
        Services.AddSingleton(Substitute.For<ICultureService>());

        var featureManager = Substitute.For<IFeatureManagerSnapshot>();
        var protectedBFiltersEnabled = scenarioContext.TryGetValue(
            ProtectedBFiltersEnabledContextKey,
            out bool enabled) && enabled;
        featureManager.IsEnabledAsync(Arg.Any<string>()).Returns(protectedBFiltersEnabled);
        Services.AddSingleton(featureManager);

        var workspaceVersionService = Substitute.For<IWorkspaceVersionService>();
        workspaceVersionService.GetLatestVersionAsync().Returns("v1.0.0");
        Services.AddSingleton(workspaceVersionService);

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

        ComponentFactories.AddStub<HomeWorkspaceCard>();

        var authorization = this.AddAuthorization();
        authorization.SetAuthorized("Workspace User");
        authorization.SetRoles(RoleConstants.CBR_OWNER_ROLE, RoleConstants.TRUSTED_ENTRA_LOGIN);
    }

    private IRenderedComponent<UserProjects> GetComponent() =>
        scenarioContext.Get<IRenderedComponent<UserProjects>>(ComponentContextKey);

    private IRenderedComponent<GcdsCheckboxes> GetCheckboxes(string name) =>
        GetComponent().FindComponents<GcdsCheckboxes>()
            .Single(component => component.Instance.Name == name);

    private static Datahub_Project CreateWorkspace(
        int id,
        string acronym,
        string name,
        ClassificationType classification = ClassificationType.Unclassified) => new()
    {
        Project_ID = id,
        Project_Acronym_CD = acronym,
        Project_Name = name,
        Project_Status_Desc = "InProgress",
        Data_Sensitivity = classification
    };

    private static Project_Role CopyRole(Project_Role.RoleNames roleName)
    {
        var role = Project_Role.GetAll().Single(candidate => candidate.Id == (int)roleName);
        return new Project_Role
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            IsExternalRole = role.IsExternalRole
        };
    }

    private static UserRoleLinks CreateUserRole(
        int id,
        PortalUser user,
        Datahub_Project workspace,
        Project_Role role) => new()
    {
        ProjectUser_ID = id,
        PortalUser = user,
        PortalUserId = user.Id,
        Project = workspace,
        Project_ID = workspace.Project_ID,
        Role = role,
        RoleId = role.Id
    };

    private static UserRoleLinks CreateExpiredUserRole(
        int id,
        PortalUser user,
        Datahub_Project workspace,
        Project_Role role) => new()
    {
        ProjectUser_ID = id,
        PortalUser = user,
        PortalUserId = user.Id,
        Project = workspace,
        Project_ID = workspace.Project_ID,
        Role = role,
        RoleId = role.Id,
        RoleExpiryDate = DateTimeOffset.UtcNow.AddDays(-1)
    };
}
