@IWebHostEnvironment
Feature: User card GCDS text
The user card presents identity information with compact GC Design System text.

    Scenario: User identity text uses GCDS styling
        Given a user card displays email and last login
        When the user card is rendered
        Then the user card uses only GCDS text
        And the user card text uses the expected sizes and zero margins
        And the user display name uses primary text
        And the user email and last login use secondary text

    Scenario: Optional user identity text remains hidden
        Given a user card hides email and last login
        When the user card is rendered
        Then only the user display name text is rendered
