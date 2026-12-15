@IWebHostEnvironment
Feature: User projects workspace permissions

    Scenario: Expired workspace role is not displayed
        Given a user projects list contains an expired workspace role
        When the user projects list is rendered
        Then expired workspaces are not displayed
