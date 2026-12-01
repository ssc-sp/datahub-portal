using System.Reflection;
using Bunit;
using Datahub.Application.Configuration;
using Datahub.Application.Services;
using Datahub.Application.Services.Notebooks;
using Datahub.Application.Services.Publishing;
using Datahub.Application.Services.ReverseProxy;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Data;
using Datahub.Core.Model.Context;
using Datahub.Core.Model.Projects;
using Datahub.Portal.Pages.Workspace;
using Datahub.Portal.Pages.Workspace.Dashboard;
using Datahub.Shared;
using Datahub.Shared.Entities;
using Datahub.SpecflowTests.Utils;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MudBlazor;
using NSubstitute;
using Reqnroll;

namespace Datahub.SpecflowTests.Steps.Workspace;

[Binding]
public sealed class WorkspaceDashboardStorageCardSteps : BunitTestSteps
{
    private const string WorkspaceAcronym = "TEST";

    private readonly DbContextOptions<DatahubProjectDBContext> _dbContextOptions =
        new DbContextOptionsBuilder<DatahubProjectDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private IRenderedComponent<WorkspaceDashboard>? _dashboard;

    [Given("a workspace dashboard has the \"(.*)\" resource")]
    public async Task GivenAWorkspaceDashboardHasTheResource(string template)
    {
        await AddWorkspace([template]);
    }

    [Given("a workspace dashboard has these resources:")]
    public async Task GivenAWorkspaceDashboardHasTheseResources(Table table)
    {
        await AddWorkspace(table.Rows.Select(row => row["template"]));
    }

    private async Task AddWorkspace(IEnumerable<string> templates)
    {
        await using var context = new DatahubProjectDBContext(_dbContextOptions);
        context.Projects.Add(new Datahub_Project
        {
            Project_Acronym_CD = WorkspaceAcronym,
            Project_Name = "Test workspace",
            Project_Phase = TerraformStatus.Completed,
            Resources =
                templates.Select(template => new Project_Resources2
                {
                    ResourceType = TerraformTemplate.GetTerraformServiceType(template),
                    Status = TerraformStatus.Completed
                }).ToList()
        });
        await context.SaveChangesAsync();
    }

    [When("the workspace dashboard is rendered")]
    public void WhenTheWorkspaceDashboardIsRendered()
    {
        Services.AddSingleton<IDbContextFactory<DatahubProjectDBContext>>(
            new SpecFlowDbContextFactory(_dbContextOptions));
        Services.AddSingleton(new DatahubPortalConfiguration());
        Services.AddSingleton(Substitute.For<IStringLocalizer>());
        Services.AddSingleton(Substitute.For<IDialogService>());
        Services.AddSingleton(Substitute.For<ICultureService>());
        Services.AddSingleton(Substitute.For<IReverseProxyConfigService>());

        var databricksApiService = Substitute.For<IDatabricksApiService>();
        databricksApiService.ListDisplayedWorkspaceRepositoriesAsync(WorkspaceAcronym)
            .Returns([]);
        Services.AddSingleton(databricksApiService);

        var workspaceVersionService = Substitute.For<IWorkspaceVersionService>();
        workspaceVersionService.GetLatestVersionAsync().Returns("latest");
        Services.AddSingleton(workspaceVersionService);

        var publishingService = Substitute.For<IOpenDataPublishingService>();
        publishingService.IsPublishingBlockedForWorkspaceAsync(WorkspaceAcronym).Returns(false);
        Services.AddSingleton(publishingService);

        var userInformationService = Substitute.For<IUserInformationService>();
        userInformationService.IsExternalUser().Returns(false);
        Services.AddSingleton(userInformationService);

        ComponentFactories.AddStub<WorkspaceInfo>();
        ComponentFactories.AddStub<ApproverActionsCard>();
        ComponentFactories.AddStub<WorkspaceAdminInfo>();
        ComponentFactories.AddStub<WorkspaceVersionCard>();
        ComponentFactories.AddStub<WorkspaceUserCardList>();
        ComponentFactories.AddStub<MudChip<string>>();

        var authorization = this.AddAuthorization();
        authorization.SetAuthorized("Test user");
        authorization.SetRoles($"{WorkspaceAcronym}{RoleConstants.ADMIN_SUFFIX}");

        _dashboard = Render<WorkspaceDashboard>(parameters => parameters
            .Add(component => component.WorkspaceAcronym, WorkspaceAcronym));
    }

    [Then("the workspace storage card is displayed")]
    public void ThenTheWorkspaceStorageCardIsDisplayed()
    {
        _dashboard!.FindComponents<StorageCard>().Should().ContainSingle();
    }

    [Then("the workspace resources are ordered as:")]
    public void ThenTheWorkspaceResourcesAreOrderedAs(Table table)
    {
        var resources = typeof(WorkspaceDashboard)
            .GetField("_resources", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(_dashboard!.Instance)
            .Should().BeAssignableTo<IEnumerable<Project_Resources2>>().Subject;

        resources.Select(resource => TerraformTemplate.NormalizeTemplateName(resource.ResourceType))
            .Should().Equal(table.Rows.Select(row => row["template"]));
    }
}
