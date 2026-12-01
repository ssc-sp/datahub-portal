@IWebHostEnvironment @WorkspaceDashboardStorageCard

Feature: Workspace dashboard storage card
  Workspace storage is represented by the workspace Terraform template resource.

  Scenario Outline: The workspace template displays the storage card
    Given a workspace dashboard has the "<template>" resource
    When the workspace dashboard is rendered
    Then the workspace storage card is displayed

    Examples:
      | template                      |
      | new-project-template          |
      | new-project-template-enhanced |
