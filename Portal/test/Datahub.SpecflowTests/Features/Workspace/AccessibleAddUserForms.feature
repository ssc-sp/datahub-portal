@IWebHostEnvironment
Feature: Accessible add-user forms
The forms used to add workspace users should be part of the page and usable without a modal dialog.

    Scenario: The Entra user form is an accessible inline region
        Given the Entra add-user form is rendered
        Then the add-user form is not a dialog
        And the Entra add-user form is labelled by its heading
        And the Entra add-user form announces step 1 of 3
        And the form uses GCDS inputs and buttons
        And the add-user form actions use button semantics
        When the user cancels the add-user form
        Then the add-user form reports that it was cancelled

    Scenario: An Entra user's selected role is submitted
        Given the Entra add-user form is rendered
        When an Entra user is selected
        Then the Entra role step is displayed
        When the Entra user's role is changed to Collaborator
        And the Entra add-user form advances to review
        Then the Entra user and role are shown for review
        When the Entra add-user form is submitted
        Then the Entra user is submitted as a Collaborator

    Scenario: A valid GC user who is not in Entra can be added
        Given the Entra add-user form is rendered
        When the unregistered GC user email "  a@ssc-spc.GC.CA  " is entered
        Then the Entra role step is displayed for the new user "a@ssc-spc.GC.CA"
        When the Entra user's role is changed to Collaborator
        And the Entra add-user form advances to review
        Then the new Entra user "a@ssc-spc.GC.CA" and role are shown for review
        When the Entra add-user form is submitted
        Then the new GC user "a@ssc-spc.GC.CA" is submitted for enrollment

    Scenario Outline: An invalid GC email is rejected before searching Entra ID
        Given the Entra add-user form is rendered
        When the invalid GC email "<email>" is entered
        Then the invalid GC email error is displayed
        And the Entra form remains on the email step
        And Entra ID was not searched

        Examples:
            | email            |
            | not-an-email     |
            | user@example.com |

    Scenario: The external user form is an accessible inline wizard
        Given the external add-user form is rendered
        Then the add-user form is not a dialog
        And the external add-user form is labelled by its heading
        And the external add-user form announces step 1 of 4
        And the form uses GCDS inputs and buttons
        And the add-user form actions use button semantics
        When the user cancels the add-user form
        Then the add-user form reports that it was cancelled

    Scenario: The external user role uses the accessible select
        Given the external add-user form is rendered
        When a valid external email address is entered
        And the external add-user form advances to user details
        Then the external role is selected with a GCDS select
        And the external account expiry uses a GCDS date input
        And the external account expiry only accepts future dates

    Scenario: A deactivated external user can be prepared for reactivation
        Given the external add-user form is rendered
        And a deactivated external user with email "deactivated.user@example.com" exists
        When the external email "deactivated.user@example.com" is entered
        Then the form identifies a deactivated user
        When the external add-user form advances to user details
        Then the reactivation account expiry is editable and in the future
