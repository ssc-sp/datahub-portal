@IWebHostEnvironment
Feature: User projects GCDS components
The user projects list uses GC Design System components for its actions, text, and workspace filters.

    Scenario: Workspace actions and text use GCDS components
        Given a user projects list contains lead and guest workspaces
        When the user projects list is rendered
        Then the user projects actions use GCDS link buttons
        And the user projects labels use GCDS text
        And the workspace filters use a collapsed GCDS disclosure
        And the workspace role filters use GCDS checkboxes
        And the workspace filters do not use MudBlazor chips

    Scenario: Workspace role checkboxes filter and clear the list
        Given a user projects list contains lead and guest workspaces
        When the user projects list is rendered
        And the Lead workspace filter is selected
        Then only the lead workspace is displayed
        And the GCDS filter summary shows 1 workspace
        And the filter disclosure shows 1 selected filter
        When the workspace role filters are cleared
        Then all workspaces are displayed
        And the filter disclosure shows no selected filters

    Scenario: Workspace role and security filters are intersected
        Given a user projects list contains lead and guest workspaces
        And Protected B workspace filters are enabled
        When the user projects list is rendered
        Then role and security filters use separate GCDS checkbox groups
        When the Lead workspace filter is selected
        And the Protected A workspace filter is selected
        Then no workspaces match the filters
        And the filter disclosure shows 2 selected filters
