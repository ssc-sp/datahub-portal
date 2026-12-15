using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Datahub.Core.Model.Achievements;
using Datahub.Core.Model.Context;
using Datahub.Core.Model.Datahub;
using Datahub.Core.Model.Projects;
using Datahub.Core.Model.Users;
using Datahub.Core.Utils;
using Datahub.Infrastructure.Queues.Messages;
using Datahub.Shared;
using Datahub.Shared.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NSubstitute;

namespace Datahub.Functions.UnitTests.Functions;

public class TerraformOutputHandlerTests
{
    private readonly ILoggerFactory _loggerFactory = Substitute.For<ILoggerFactory>();

    private DatahubProjectDBContext _context;

    private TerraformOutputHandler _terraformOutputHandler;

    [SetUp]
    public void Setup()
    {
        // setup the DatahubProjectDBContext in a in-memory database for testing
        var options = new DbContextOptionsBuilder<SqlServerDatahubContext>()
            .UseInMemoryDatabase(databaseName: "DatahubProjectDBContext")
            .Options;

        _context = new SqlServerDatahubContext(options);

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
         

        _terraformOutputHandler = new TerraformOutputHandler(_loggerFactory, _context, null, null, null);
    }

    [TearDown]
    public void TearDown()
    { 
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _loggerFactory?.Dispose(); 
    }


    [Test]
    public async Task FindEarliestResourceRequestsInProcess()
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "TESTPROJ"
        };
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };
        
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        var earlyrequest = DateTime.UtcNow;
        var laterequest = DateTime.UtcNow.AddMinutes(5);

        var storageResources = new List<Project_Resources2>
        {
            new Project_Resources2
            {
                Project = project,
                RequestedBy = currentPortalUser,
                ResourceType = TerraformTemplate.GetTerraformServiceType(TerraformTemplate.NewProjectTemplate),
                RequestedAt = laterequest,
                Status = TerraformStatus.CreateRequested
            },
            new Project_Resources2
            {
                Project = project,
                RequestedBy = currentPortalUser,
                ResourceType = TerraformTemplate.GetTerraformServiceType(TerraformTemplate.AzurePostgres),
                RequestedAt = earlyrequest,
                Status = TerraformStatus.CreateRequested
            },
            new Project_Resources2
            {
                Project = project,
                RequestedBy = currentPortalUser,
                ResourceType = TerraformTemplate.GetTerraformServiceType(TerraformTemplate.AzureDatabricks),
                RequestedAt = earlyrequest,
                Status = TerraformStatus.CreateRequested
            }
        };
        
        _context.Project_Resources2.AddRange(storageResources);
        await _context.SaveChangesAsync();

        var testPipeLineId = 1234;
        var terraformOutput = TerraformOutputHelper.GetExpectedTerraformInput(project, testPipeLineId);

        // pass the terraform output to the output variables
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);

        await _terraformOutputHandler.ProcessTerraformInputVariables(outputVariables!);

        var processedResources = await _context.Project_Resources2.OrderBy(r => r.RequestedAt).ToListAsync();

        Assert.That(processedResources, Is.Not.Null);
        Assert.That(processedResources.Count, Is.EqualTo(3));
        Assert.That(processedResources[0].PipelineId, Is.EqualTo(testPipeLineId));
        Assert.That(processedResources[1].PipelineId, Is.EqualTo(testPipeLineId));
        Assert.That(processedResources[2].PipelineId, Is.Null);
    }

    [Test]
    public async Task ShouldProcessAzureStorageBlobOutputVariables()
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "STORAGE"
        };
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null!},
        };
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        var storageResource = new Project_Resources2
        {
            Project = project,
            RequestedBy = currentPortalUser,
            ResourceType = TerraformTemplate.GetTerraformServiceType(TerraformTemplate.NewProjectTemplate)
        };

        _context.Project_Resources2.Add(storageResource);
        await _context.SaveChangesAsync();


        var terraformOutput = TerraformOutputHelper.GetExpectedTerraformOutput(project);

        // pass the terraform output to the output variables
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);
        await _terraformOutputHandler.ProcessAzureStorageBlob(outputVariables!);

        var processedResource = await _context.Project_Resources2.FirstOrDefaultAsync(r => r.Project == project);

        Assert.That(processedResource, Is.Not.Null);
        Assert.That(processedResource!.CreatedAt, Is.Not.Null);
        Assert.That(processedResource.CreatedAt, Is.GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-10)));


        var processedResourceJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.JsonContent, deserializeOptions);
        var accountName = outputVariables![TerraformVariables.OutputAzureStorageAccountName];
        var containerName = outputVariables[TerraformVariables.OutputAzureStorageContainerName];
        var resourceGroupName = outputVariables[TerraformVariables.OutputAzureResourceGroupName];

        Assert.That(processedResourceJsonContent, Is.Not.Null);
        Assert.That(processedResourceJsonContent!["storage_account"], Is.EqualTo(accountName.Value));
        Assert.That(processedResourceJsonContent!["container"], Is.EqualTo(containerName.Value));
        Assert.That(processedResourceJsonContent!["resource_group_name"], Is.EqualTo(resourceGroupName.Value));
        Assert.That(processedResourceJsonContent!["storage_type"], Is.EqualTo(TerraformVariables.AzureStorageType));

        var processedResourceInputJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.InputJsonContent,
                deserializeOptions);

        Assert.That(processedResourceInputJsonContent, Is.Not.Null);
        Assert.That(processedResourceInputJsonContent!["storage_type"],
            Is.EqualTo(TerraformVariables.AzureStorageType));
    }


    [TestCase(TerraformTemplate.AzureDatabricks)]
    [TestCase(TerraformTemplate.AzureDatabricksEnhanced)]
    public async Task ShouldProcessAzureDatabricksOutputVariables(string template)
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "DATABRICKS"
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        var databricksResource = new Project_Resources2
        {
            Project = project,
            RequestedBy = currentPortalUser,
            ResourceType = TerraformTemplate.GetTerraformServiceType(template)
        };
        _context.Project_Resources2.Add(databricksResource);
        await _context.SaveChangesAsync();

        // stub in fake databricks workspace id and url
        var fakeWorkspaceId = "fake-databricks-workspace-id";
        var fakeWorkspaceUrl = "fake-databricks-workspace-url";
        var terraformOutput =
            TerraformOutputHelper.GetExpectedTerraformOutput(project, fakeWorkspaceId, fakeWorkspaceUrl);
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);


        await _terraformOutputHandler.ProcessAzureDatabricks(outputVariables!);

        var processedResource = await _context.Project_Resources2.FirstOrDefaultAsync(r => r.Project == project);

        Assert.That(processedResource, Is.Not.Null);
        Assert.That(processedResource!.CreatedAt, Is.Not.Null);
        Assert.That(processedResource.CreatedAt, Is.GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-10)));

        var processedResourceJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.JsonContent, deserializeOptions);
        var workspaceId = outputVariables![TerraformVariables.OutputAzureDatabricksWorkspaceId];
        var workspaceUrl = outputVariables[TerraformVariables.OutputAzureDatabricksWorkspaceUrl];
        var workspaceName = outputVariables[TerraformVariables.OutputAzureDatabricksWorkspaceName];

        Assert.That(processedResourceJsonContent, Is.Not.Null);
        Assert.That(processedResourceJsonContent!["workspace_id"], Is.EqualTo(workspaceId.Value));
        Assert.That(processedResourceJsonContent!["workspace_url"], Is.EqualTo(workspaceUrl.Value));
        Assert.That(processedResourceJsonContent!["workspace_name"], Is.EqualTo(workspaceName.Value));

        var processedResourceInputJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.InputJsonContent,
                deserializeOptions);

        Assert.That(processedResourceInputJsonContent, Is.Not.Null);
    }

    [TestCase(TerraformTemplate.AzureAppService)]
    [TestCase(TerraformTemplate.AzureAppServiceEnhanced)]
    public async Task ShouldProcessAzureWebAppOutputVariables(string template)
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "WEBAPP",
            WebAppUrlRewritingEnabled = false
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        var webAppResource = new Project_Resources2
        {
            Project = project,
            RequestedBy = currentPortalUser,
            ResourceType = TerraformTemplate.GetTerraformServiceType(template)
        };

        _context.Project_Resources2.Add(webAppResource);
        await _context.SaveChangesAsync();

        var terraformOutput = TerraformOutputHelper.GetExpectedTerraformOutput(project);
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);

        await _terraformOutputHandler.ProcessAzureWebApp(outputVariables!);

        var processedResource = await _context.Project_Resources2.FirstOrDefaultAsync(r => r.Project == project);

        Assert.That(processedResource, Is.Not.Null);
        Assert.That(processedResource!.CreatedAt, Is.Not.Null);
        Assert.That(processedResource.CreatedAt, Is.GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-10)));

        var processedResourceJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.JsonContent, deserializeOptions);
        var webAppId = outputVariables![TerraformVariables.OutputAzureAppServiceId];
        var webAppHostname = outputVariables[TerraformVariables.OutputAzureAppServiceHostName];

        Assert.That(processedResourceJsonContent, Is.Not.Null);
        Assert.That(processedResourceJsonContent!["app_service_id"], Is.EqualTo(webAppId.Value));
        Assert.That(processedResourceJsonContent!["app_service_hostname"], Is.EqualTo(webAppHostname.Value));

        var processedResourceInputJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.InputJsonContent,
                deserializeOptions);

        Assert.That(processedResourceInputJsonContent, Is.Not.Null);

        var updatedProject = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Project_Acronym_CD == project.Project_Acronym_CD);

        Assert.That(updatedProject, Is.Not.Null);
        Assert.That(updatedProject!.WebApp_URL, Is.EqualTo(webAppHostname.Value));
        Assert.That(updatedProject!.WebAppEnabled, Is.True);
        Assert.That(updatedProject!.WebAppUrlRewritingEnabled, Is.True);
    }

    [TestCase(TerraformTemplate.AzureAppService)]
    [TestCase(TerraformTemplate.AzureAppServiceEnhanced)]
    public async Task ShouldKeepUrlRewritingChoiceWhenWebAppIsUpdated(string template)
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "WEBAPPUPD",
            WebAppUrlRewritingEnabled = false
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        _context.Project_Resources2.Add(new Project_Resources2
        {
            Project = project,
            RequestedBy = currentPortalUser,
            ResourceType = TerraformTemplate.GetTerraformServiceType(template),
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        });
        await _context.SaveChangesAsync();

        var outputVariables = JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(
            TerraformOutputHelper.GetExpectedTerraformOutput(project),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        await _terraformOutputHandler.ProcessAzureWebApp(outputVariables!);

        var updatedProject = await _context.Projects
            .AsNoTracking()
            .FirstAsync(p => p.Project_Acronym_CD == project.Project_Acronym_CD);

        Assert.That(updatedProject.WebAppEnabled, Is.True);
        Assert.That(updatedProject.WebAppUrlRewritingEnabled, Is.False);
    }

    [TestCase(TerraformTemplate.AzurePostgres)]
    [TestCase(TerraformTemplate.AzurePostgresEnhanced)]
    public async Task ShouldProcessAzurePostgresOutputVariables(string template)
    {
        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "POSTGRES"
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };
        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();

        var postgresResource = new Project_Resources2
        {
            Project = project,
            RequestedBy = currentPortalUser,
            ResourceType = TerraformTemplate.GetTerraformServiceType(template)
        };

        _context.Project_Resources2.Add(postgresResource);
        await _context.SaveChangesAsync();

        var terraformOutput = TerraformOutputHelper.GetExpectedTerraformOutput(project);
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);

        await _terraformOutputHandler.ProcessAzurePostgres(outputVariables!);

        var processedResource = await _context.Project_Resources2.FirstOrDefaultAsync(r => r.Project == project);

        Assert.That(processedResource, Is.Not.Null);
        Assert.That(processedResource!.CreatedAt, Is.Not.Null);
        Assert.That(processedResource.CreatedAt, Is.GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-10)));

        var processedResourceJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.JsonContent, deserializeOptions);
        var postgresDatabaseName = outputVariables![TerraformVariables.OutputAzurePostgresDatabaseName];
        var postgresDns = outputVariables[TerraformVariables.OutputAzurePostgresDns];
        var postgresId = outputVariables[TerraformVariables.OutputAzurePostgresId];
        var postgresSecretNameAdmin = outputVariables[TerraformVariables.OutputAzurePostgresSecretNameAdmin];
        var postgresSecretNamePassword = outputVariables[TerraformVariables.OutputAzurePostgresSecretNamePassword];
        var postgresServerName = outputVariables[TerraformVariables.OutputAzurePostgresServerName];

        Assert.That(processedResourceJsonContent, Is.Not.Null);
        Assert.That(processedResourceJsonContent!["postgres_id"], Is.EqualTo(postgresId.Value));
        Assert.That(processedResourceJsonContent!["postgres_dns"], Is.EqualTo(postgresDns.Value));
        Assert.That(processedResourceJsonContent!["postgres_db_name"], Is.EqualTo(postgresDatabaseName.Value));
        Assert.That(processedResourceJsonContent!["postgres_secret_name_admin"],
            Is.EqualTo(postgresSecretNameAdmin.Value));
        Assert.That(processedResourceJsonContent!["postgres_secret_name_password"],
            Is.EqualTo(postgresSecretNamePassword.Value));
        Assert.That(processedResourceJsonContent!["postgres_server_name"], Is.EqualTo(postgresServerName.Value));

        var processedResourceInputJsonContent =
            JsonSerializer.Deserialize<Dictionary<string, string>>(processedResource!.InputJsonContent,
                deserializeOptions);

        Assert.That(processedResourceInputJsonContent, Is.Not.Null);
    }

    [Test]    
    public async Task ShouldProcessWorkspaceTemplateOutputVariables()
    {

        var resource = new Project_Resources2
        {
            ResourceType = TerraformTemplate.GetTerraformServiceType(TerraformTemplate.NewProjectTemplate)
        };

        var project = new Datahub_Project()
        {
            Project_Acronym_CD = "NEWWORKSPACE",
            Resources = new List<Project_Resources2>
            {
                resource
            }
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var currentPortalUser = new PortalUser
        {
            Email = "tst",
            EntraUser = new() { GraphGuid = Guid.NewGuid().ToString(), PortalUser = null! },
        };

        _context.PortalUsers.Add(currentPortalUser);
        await _context.SaveChangesAsync();
         

        var terraformOutput = TerraformOutputHelper.GetExpectedTerraformOutput(project);
        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var outputVariables =
            JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(terraformOutput,
                deserializeOptions);

        await _terraformOutputHandler.ProcessWorkspaceStatus(outputVariables!);

        var updatedProject = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Project_Acronym_CD == project.Project_Acronym_CD);


        Assert.That(updatedProject, Is.Not.Null);
    }

    [TestCase(TerraformTemplate.NewProjectTemplate)]
    [TestCase(TerraformTemplate.NewProjectTemplateEnhanced)]
    public async Task ShouldCompleteWorkspaceTemplateResource(string workspaceTemplate)
    {
        var resource = new Project_Resources2
        {
            ResourceType = TerraformTemplate.GetTerraformServiceType(workspaceTemplate),
            Status = TerraformStatus.CreateRequested
        };

        var project = new Datahub_Project
        {
            Project_Acronym_CD = $"WS{Guid.NewGuid():N}"[..10].ToUpper(),
            Resources = [resource]
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var outputVariables = JsonSerializer.Deserialize<Dictionary<string, TerraformOutputVariable>>(
            TerraformOutputHelper.GetExpectedTerraformOutput(project),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        await _terraformOutputHandler.ProcessWorkspaceStatus(outputVariables!);
        await _terraformOutputHandler.ProcessAzureStorageBlob(outputVariables!);

        var updatedResource = await _context.Project_Resources2
            .AsNoTracking()
            .SingleAsync(r => r.ProjectId == project.Project_ID);

        Assert.That(updatedResource.Status, Is.EqualTo(TerraformStatus.Completed));
        Assert.That(updatedResource.JsonContent, Does.Contain("storage_account"));
    }

    [Test]
    public async Task Run_ShouldThrowOnBadParams()
    {
        // Arrange
        var terraformMessage = new Dictionary<string, TerraformOutputVariable>
        {
            { TerraformVariables.OutputAzureAppServiceStatus, new TerraformOutputVariable() {  Value = "aaa" } }
        };
        var messageEnvelope = new
        {
            message = terraformMessage
        };
        var messageBody = JsonSerializer.Serialize(messageEnvelope);
        var serviceBusReceivedMessage = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: new BinaryData(messageBody));

        // Act
        Func<Task> act = async () => await _terraformOutputHandler.RunAsync(serviceBusReceivedMessage);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Test]
    public async Task TryDeserializeMessage_ShouldDeserializeMessageWithWrapper()
    {
        // Arrange - Terraform output message with wrapper (first JSON example)
        var terraformOutputMessage = new Dictionary<string, TerraformOutputVariable>
        {
            { "azure_databricks_module_status", new TerraformOutputVariable { Value = "completed" } },
            { "azure_databricks_workspace_id", new TerraformOutputVariable { Value = "test-workspace-id" } },
            { "azure_databricks_workspace_name", new TerraformOutputVariable { Value = "test-workspace-name" } },
            { "azure_databricks_workspace_url", new TerraformOutputVariable { Value = "test-workspace-url.azuredatabricks.net" } },
            { "azure_resource_group_name", new TerraformOutputVariable { Value = "test-resource-group" } },
            { "azure_storage_account_name", new TerraformOutputVariable { Value = "teststorageaccount" } },
            { "azure_storage_blob_status", new TerraformOutputVariable { Value = "completed" } },
            { "azure_storage_container_name", new TerraformOutputVariable { Value = "test-container" } },
            { "new_project_template", new TerraformOutputVariable { Value = "completed" } },
            { "project_cd", new TerraformOutputVariable { Value = "TD1" } },
            { "workspace_version", new TerraformOutputVariable { Value = "v5.2.1" } }
        };

        var messageEnvelope = new { message = terraformOutputMessage };
        var messageBody = JsonSerializer.Serialize(messageEnvelope);
        var serviceBusReceivedMessage = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: new BinaryData(messageBody));

        // Act - Use reflection to call the private method
        var method = typeof(TerraformOutputHandler).GetMethod("TryDeserializeMessage", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var result = await (Task<Dictionary<string, TerraformOutputVariable>?>)method!.Invoke(
            _terraformOutputHandler, new object[] { serviceBusReceivedMessage })!;

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Count, Is.EqualTo(11));
        Assert.That(result["project_cd"].Value, Is.EqualTo("TD1"));
        Assert.That(result["azure_databricks_module_status"].Value, Is.EqualTo("completed"));
        Assert.That(result["workspace_version"].Value, Is.EqualTo("v5.2.1"));
    }

    [Test]
    public async Task TryDeserializeMessage_ShouldDeserializeMessageWithoutWrapper()
    {
        // Arrange - Terraform input message without wrapper (second JSON example)
        var pipelineMessage = new Dictionary<string, TerraformOutputVariable>
        {
            { "pipeline_run_id", new TerraformOutputVariable { Value = "12345" } },
            { "pipeline_run_url", new TerraformOutputVariable { Value = "https://test.example.com/build/12345" } },
            { "project_cd", new TerraformOutputVariable { Value = "TD1" } }
        };

        // Serialize WITHOUT the message wrapper
        var messageBody = JsonSerializer.Serialize(pipelineMessage);
        var serviceBusReceivedMessage = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: new BinaryData(messageBody));

        // Act - Use reflection to call the private method
        var method = typeof(TerraformOutputHandler).GetMethod("TryDeserializeMessage", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var result = await (Task<Dictionary<string, TerraformOutputVariable>?>)method!.Invoke(
            _terraformOutputHandler, new object[] { serviceBusReceivedMessage })!;

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Count, Is.EqualTo(3));
        Assert.That(result["pipeline_run_id"].Value, Is.EqualTo("12345"));
        Assert.That(result["pipeline_run_url"].Value, Is.EqualTo("https://test.example.com/build/12345"));
        Assert.That(result["project_cd"].Value, Is.EqualTo("TD1"));
    }

    [Test]
    public async Task TryDeserializeMessage_ShouldReturnNullForInvalidJson()
    {
        // Arrange - Invalid JSON
        var invalidJson = "{ this is not valid json }";
        var serviceBusReceivedMessage = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: new BinaryData(invalidJson));

        // Act - Use reflection to call the private method
        var method = typeof(TerraformOutputHandler).GetMethod("TryDeserializeMessage", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var result = await (Task<Dictionary<string, TerraformOutputVariable>?>)method!.Invoke(
            _terraformOutputHandler, new object[] { serviceBusReceivedMessage })!;

        // Assert - Should return null for invalid JSON
        Assert.That(result, Is.Null);
    }
}
