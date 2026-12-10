using Bunit;
using Datahub.Application.Services.UserManagement;
using Datahub.Core.Components.Buttons;
using Datahub.Portal.Pages.Workspace.WebApp;
using Datahub.Shared.Entities.WorkspaceToolConfiguration;
using Datahub.SpecflowTests.Utils;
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
public sealed class AccessibleWebAppConfigurationFormSteps : BunitTestSteps, IDisposable
{
    private const int ContainerStep = 2;
    private const int ReviewStep = 3;

    private IRenderedComponent<WebAppConfigurationForm>? _form;
    private AppServiceConfiguration? _initialConfiguration;
    private AppServiceConfiguration? _submittedConfiguration;
    private bool _cancelled;

    [Given("the web app configuration form has an existing configuration")]
    public void GivenTheWebAppConfigurationFormHasAnExistingConfiguration()
    {
        RenderForm(new AppServiceConfiguration
        {
            ContainerImage = "ghcr.io/example/app:1.0",
            ContainerPort = 8080,
            Id = "app-id"
        });
    }

    [Given("the web app configuration form is empty")]
    public void GivenTheWebAppConfigurationFormIsEmpty()
    {
        RenderForm(new AppServiceConfiguration());
    }

    [Then("the web app configuration is a labelled inline region")]
    public void ThenTheWebAppConfigurationIsALabelledInlineRegion()
    {
        var form = GetForm();
        var region = form.Find("section[role='region']");
        region.Id.Should().Be("web-app-configuration-form");
        region.GetAttribute("aria-labelledby").Should().Be("web-app-configuration-heading");
        form.Find("#web-app-configuration-heading").TextContent.Trim()
            .Should().Be("Configure Web Application");
        form.FindAll("[role='dialog']").Should().BeEmpty();
        form.FindComponents<MudDialog>().Should().BeEmpty();
    }

    [Then("the web app configuration uses GCDS controls")]
    public async Task ThenTheWebAppConfigurationUsesGcdsControls()
    {
        var form = GetForm();
        var stepper = form.FindComponent<GcdsStepper>();
        stepper.Instance.CurrentStep.Should().Be(1);
        stepper.Instance.TotalSteps.Should().Be(3);
        stepper.Markup.Should().Contain("Additional Information");
        form.FindComponents<GcdsNotice>().Should().ContainSingle();
        form.FindComponents<GcdsButton>().Should().HaveCount(2)
            .And.OnlyContain(button => button.Instance.Type == GcdsButtonType.Button);
        form.FindComponents<DHButton>().Should().BeEmpty();
        form.FindComponents<MudSelect<string>>().Should().BeEmpty();
        form.FindComponents<MudTextField<string>>().Should().BeEmpty();

        await NavigateToStepAsync(ContainerStep);
        FindInput("web-app-container-image").Instance.Value.Should().Be("ghcr.io/example/app:1.0");
        var port = FindInput("web-app-container-port");
        port.Instance.Type.Should().Be(GcdsInputType.Number);
        port.Instance.Value.Should().Be("8080");
    }

    [When("I clear the web app container image")]
    public Task WhenIClearTheWebAppContainerImage() => EnterAsync("web-app-container-image", string.Empty);

    [When("I enter the web app container image {string}")]
    public Task WhenIEnterTheWebAppContainerImage(string image) => EnterAsync("web-app-container-image", image);

    [When("I enter the web app container port {string}")]
    public Task WhenIEnterTheWebAppContainerPort(string port) => EnterAsync("web-app-container-port", port);

    [When("I save the web app configuration")]
    public async Task WhenISaveTheWebAppConfiguration()
    {
        await NavigateToStepAsync(ReviewStep);
        if (CurrentStep == ReviewStep)
        {
            await ClickButtonAsync("Save");
        }
    }

    [When("I advance to the web app configuration review")]
    public Task WhenIAdvanceToTheWebAppConfigurationReview() => NavigateToStepAsync(ReviewStep);

    [Then("the web app configuration is not submitted")]
    public void ThenTheWebAppConfigurationIsNotSubmitted()
    {
        _submittedConfiguration.Should().BeNull();
        CurrentStep.Should().Be(ContainerStep);
    }

    [Then("the web app container image is required")]
    public void ThenTheWebAppContainerImageIsRequired()
    {
        FindInput("web-app-container-image").Instance.ErrorMessage.Should().Be("Container image is required");
        FindInput("web-app-container-port").Instance.ErrorMessage.Should().BeNull();
    }

    [Then("the web app container image and port errors are displayed")]
    public void ThenTheWebAppContainerImageAndPortErrorsAreDisplayed()
    {
        FindInput("web-app-container-image").Instance.ErrorMessage
            .Should().Be("Enter an image name such as ghcr.io/my-org/my-app:latest, without https://");
        FindInput("web-app-container-port").Instance.ErrorMessage
            .Should().Be("Enter a port number between 1 and 65535");
    }

    [Then("the web app configuration review contains {string} on port {string}")]
    public void ThenTheWebAppConfigurationReviewContains(string image, string port)
    {
        CurrentStep.Should().Be(ReviewStep);
        var markup = GetForm().Markup;
        markup.Should().Contain(image).And.Contain($"Container port:</strong> {port}");
    }

    [Then("the web app configuration {string} on port {int} is submitted")]
    public void ThenTheWebAppConfigurationIsSubmitted(string image, int port)
    {
        _submittedConfiguration.Should().NotBeNull();
        _submittedConfiguration!.ContainerImage.Should().Be(image);
        _submittedConfiguration.ContainerPort.Should().Be(port);
        _submittedConfiguration.IsLegacyComposeConfiguration.Should().BeFalse();
    }

    [Given("the web app configuration form has an existing private image configuration")]
    public void GivenTheWebAppConfigurationFormHasAnExistingPrivateImageConfiguration()
    {
        RenderForm(new AppServiceConfiguration
        {
            ContainerImage = "ghcr.io/example/private-app:1.0",
            ContainerPort = 8080,
            IsPrivateImage = true,
            Id = "app-id"
        });
    }

    [When("I mark the web app image as private")]
    public Task WhenIMarkTheWebAppImageAsPrivate() => SetPrivateImageAsync(true);

    [When("I mark the web app image as public")]
    public Task WhenIMarkTheWebAppImageAsPublic() => SetPrivateImageAsync(false);

    [When("I enter the web app registry username {string} and password {string}")]
    public async Task WhenIEnterTheWebAppRegistryCredentials(string username, string password)
    {
        await EnterAsync("web-app-registry-username", username);
        await EnterAsync("web-app-registry-password", password);
    }

    [Then("the web app registry credentials are required")]
    public void ThenTheWebAppRegistryCredentialsAreRequired()
    {
        var username = FindInput("web-app-registry-username");
        var password = FindInput("web-app-registry-password");
        username.Instance.ErrorMessage.Should().Be("Registry username is required");
        password.Instance.ErrorMessage.Should().Be("Registry password or access token is required");
        username.Instance.Type.Should().Be(GcdsInputType.Password);
        password.Instance.Type.Should().Be(GcdsInputType.Password);
    }

    [Then("the web app configuration review masks the registry credentials")]
    public void ThenTheWebAppConfigurationReviewMasksTheRegistryCredentials()
    {
        CurrentStep.Should().Be(ReviewStep);
        var markup = GetForm().Markup;
        markup.Should().Contain("Private registry:</strong> Yes")
            .And.Contain("Registry username:</strong> ********")
            .And.NotContain("my-user")
            .And.NotContain("my-token");
    }

    [Then("the private web app configuration is submitted with username {string} and password {string}")]
    public void ThenThePrivateWebAppConfigurationIsSubmittedWithCredentials(string username, string password)
    {
        _submittedConfiguration.Should().NotBeNull();
        _submittedConfiguration!.IsPrivateImage.Should().BeTrue();
        _submittedConfiguration.RegistryUsername.Should().Be(username);
        _submittedConfiguration.RegistryPassword.Should().Be(password);
    }

    [Then("the private web app configuration is submitted without new registry credentials")]
    public void ThenThePrivateWebAppConfigurationIsSubmittedWithoutNewCredentials()
    {
        _submittedConfiguration.Should().NotBeNull();
        _submittedConfiguration!.IsPrivateImage.Should().BeTrue();
        _submittedConfiguration.RegistryUsername.Should().BeNullOrEmpty();
        _submittedConfiguration.RegistryPassword.Should().BeNullOrEmpty();
    }

    [Then("the web app configuration is submitted as a public image")]
    public void ThenTheWebAppConfigurationIsSubmittedAsAPublicImage()
    {
        _submittedConfiguration.Should().NotBeNull();
        _submittedConfiguration!.IsPrivateImage.Should().BeFalse();
        _submittedConfiguration.RegistryUsername.Should().BeNull();
        _submittedConfiguration.RegistryPassword.Should().BeNull();
    }

    [When("I edit and cancel the web app configuration")]
    public async Task WhenIEditAndCancelTheWebAppConfiguration()
    {
        await EnterAsync("web-app-container-image", "ghcr.io/example/changed:2.0");
        await ClickButtonAsync("Cancel");
    }

    [Then("the web app configuration reports cancellation")]
    public void ThenTheWebAppConfigurationReportsCancellation()
    {
        _cancelled.Should().BeTrue();
        _submittedConfiguration.Should().BeNull();
    }

    [Then("the original web app configuration is unchanged")]
    public void ThenTheOriginalWebAppConfigurationIsUnchanged()
    {
        _initialConfiguration.Should().NotBeNull();
        _initialConfiguration!.ContainerImage.Should().Be("ghcr.io/example/app:1.0");
        _initialConfiguration.ContainerPort.Should().Be(8080);
    }

    private async Task EnterAsync(string inputId, string value)
    {
        await NavigateToStepAsync(ContainerStep);
        var input = FindInput(inputId);
        await input.InvokeAsync(() => input.Instance.ValueChanged.InvokeAsync(value));
    }

    private async Task SetPrivateImageAsync(bool isPrivate)
    {
        await NavigateToStepAsync(ContainerStep);
        var checkboxes = GetForm().FindComponents<GcdsCheckboxes>()
            .Single(candidate => candidate.Instance.Name == "web-app-private-image");
        string[] value = isPrivate ? ["private"] : [];
        await checkboxes.InvokeAsync(() => checkboxes.Instance.ValueChanged.InvokeAsync(value));
    }

    private void RenderForm(AppServiceConfiguration configuration)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();

        var localizer = Substitute.For<IStringLocalizer>();
        localizer[Arg.Any<string>()]
            .Returns(call => new LocalizedString(call.ArgAt<string>(0), call.ArgAt<string>(0)));
        localizer[Arg.Any<string>(), Arg.Any<object[]>()]
            .Returns(call => new LocalizedString(
                call.ArgAt<string>(0),
                string.Format(call.ArgAt<string>(0), call.ArgAt<object[]>(1))));
        Services.AddSingleton(localizer);
        Services.AddSingleton(Substitute.For<ICultureService>());

        _initialConfiguration = configuration;
        _form = Render<WebAppConfigurationForm>(parameters => parameters
            .Add(component => component.Configuration, configuration)
            .Add(component => component.OnSubmit, submitted => _submittedConfiguration = submitted)
            .Add(component => component.OnCancelled, () => _cancelled = true));
    }

    private IRenderedComponent<GcdsInput> FindInput(string id)
        => GetForm().FindComponents<GcdsInput>().Single(input => input.Instance.Id == id);

    private async Task ClickButtonAsync(string text)
    {
        var button = GetForm().FindComponents<GcdsButton>()
            .Single(candidate => candidate.Markup.Contains(text, StringComparison.Ordinal));
        await button.InvokeAsync(() => button.Instance.OnClick.InvokeAsync());
    }

    private int CurrentStep => GetForm().FindComponent<GcdsStepper>().Instance.CurrentStep;

    private async Task NavigateToStepAsync(int step)
    {
        while (CurrentStep < step)
        {
            var previousStep = CurrentStep;
            await ClickButtonAsync("Next");
            if (CurrentStep == previousStep)
            {
                break;
            }
        }
    }

    private IRenderedComponent<WebAppConfigurationForm> GetForm()
        => _form ?? throw new InvalidOperationException("The web app configuration form has not been rendered.");

    void IDisposable.Dispose()
    {
        // BunitTestSteps disposes the context asynchronously in its AfterScenario hook.
    }
}
