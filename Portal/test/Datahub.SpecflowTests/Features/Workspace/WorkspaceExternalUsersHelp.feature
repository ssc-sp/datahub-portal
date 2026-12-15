@IWebHostEnvironment
@WorkspaceExternalUsersHelp
Feature: Workspace external users help
    Workspace leads can understand how external users activate their accounts.

    Scenario: Activation guidance explains the code and acceptance page
        Given a workspace lead is on the external workspace users page
        Then the external user activation guidance should be collapsed
        And the activation code guidance should explain the workspace lead's responsibility
        And the code acceptance page guidance should explain the automatically emailed link
        And the activation guidance should explain the 24-hour deadline
