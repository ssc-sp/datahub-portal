@IWebHostEnvironment
Feature: Accessible web app configuration form
The web app configuration should be part of the page and use GC Design System controls.

    Scenario: The form is an accessible inline region
        Given the web app configuration form has an existing configuration
        Then the web app configuration is a labelled inline region
        And the web app configuration uses GCDS controls

    Scenario: The container image is required
        Given the web app configuration form is empty
        When I clear the web app container image
        And I save the web app configuration
        Then the web app configuration is not submitted
        And the web app container image is required

    Scenario: The container image and port are validated
        Given the web app configuration form is empty
        When I enter the web app container image "https://ghcr.io/my-org/my-app:latest"
        And I enter the web app container port "70000"
        And I save the web app configuration
        Then the web app configuration is not submitted
        And the web app container image and port errors are displayed

    Scenario: The port defaults to 80
        Given the web app configuration form is empty
        When I enter the web app container image "ghcr.io/my-org/my-app:latest"
        And I advance to the web app configuration review
        Then the web app configuration review contains "ghcr.io/my-org/my-app:latest" on port "80"

    Scenario: The existing configuration is submitted
        Given the web app configuration form has an existing configuration
        When I save the web app configuration
        Then the web app configuration "ghcr.io/example/app:1.0" on port 8080 is submitted
        And the original web app configuration is unchanged

    Scenario: A new image and port are submitted
        Given the web app configuration form is empty
        When I enter the web app container image " nginx:1.27 "
        And I enter the web app container port "3838"
        And I save the web app configuration
        Then the web app configuration "nginx:1.27" on port 3838 is submitted

    Scenario: A private image needs registry credentials
        Given the web app configuration form is empty
        When I enter the web app container image "ghcr.io/my-org/private-app:latest"
        And I mark the web app image as private
        And I save the web app configuration
        Then the web app configuration is not submitted
        And the web app registry credentials are required

    Scenario: A private image is submitted with its registry credentials
        Given the web app configuration form is empty
        When I enter the web app container image "ghcr.io/my-org/private-app:latest"
        And I mark the web app image as private
        And I enter the web app registry username " my-user " and password " my-token "
        And I advance to the web app configuration review
        Then the web app configuration review masks the registry credentials
        When I save the web app configuration
        Then the private web app configuration is submitted with username "my-user" and password "my-token"

    Scenario: A private image keeps its saved credentials when they are left blank
        Given the web app configuration form has an existing private image configuration
        When I save the web app configuration
        Then the private web app configuration is submitted without new registry credentials

    Scenario: A private image can be made public
        Given the web app configuration form has an existing private image configuration
        When I mark the web app image as public
        And I save the web app configuration
        Then the web app configuration is submitted as a public image

    Scenario: Cancelling does not change the configuration
        Given the web app configuration form has an existing configuration
        When I edit and cancel the web app configuration
        Then the web app configuration reports cancellation
        And the original web app configuration is unchanged
