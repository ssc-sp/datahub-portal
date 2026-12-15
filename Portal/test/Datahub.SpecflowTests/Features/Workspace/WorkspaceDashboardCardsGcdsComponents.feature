@IWebHostEnvironment
Feature: Workspace dashboard card GCDS components
Workspace dashboard cards use GC Design System components without changing their actions or states.

    Scenario: Completed workspace resource cards use GCDS content and actions
        When completed workspace resource cards are rendered
        Then each resource card uses GCDS headings and text
        And each resource card uses GCDS action buttons
        And the resource card action destinations are preserved

    Scenario: Provisioning workspace resource cards retain their progress control
        When provisioning workspace resource cards are rendered
        Then each resource card displays the provisioning control

    Scenario: Blocked publishing uses the GCDS action button
        Given workspace publishing is enabled and blocked
        When the completed storage card is rendered
        And the blocked publishing action is selected
        Then the publishing blocked dialog is displayed

    Scenario: Workspace version states use GCDS content
        When current outdated and unknown workspace version cards are rendered
        Then each version card uses a GCDS notice with the version content
        And each version card notice role and content reflect its status

    Scenario: Workspace user list uses GCDS text and actions
        When the workspace user list is rendered
        Then the user list uses the GCDS heading hierarchy and screen reader text
        And the user list uses a GCDS link for viewing all users
