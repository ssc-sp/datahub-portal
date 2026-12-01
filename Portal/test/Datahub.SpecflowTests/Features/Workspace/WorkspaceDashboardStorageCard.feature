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

  Scenario: Workspace cards use the intended display order
    Given a workspace dashboard has these resources:
      | template             |
      | azure-app-service    |
      | azure-postgres       |
      | azure-databricks     |
      | new-project-template |
    When the workspace dashboard is rendered
    Then the workspace resources are ordered as:
      | template             |
      | new-project-template |
      | azure-databricks     |
      | azure-postgres       |
      | azure-app-service    |
