@Reset
Feature: Reset Button Functionality
  As a user
  I want the Reset button to clear all fields and return the form to its initial state

  Background:
    Given the user is on the "Get a Quote" page

  Scenario Outline: Reset clears mandatory data
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    When the user clicks the "Reset" button
    Then all entered data should be cleared and form returns to initial state

    Examples:
      | scenarioType |
      | mandatory    |

  Scenario Outline: Reset clears all data
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    And user fills phone number and date of birth for "<scenarioType>"
    And user selects Country of Origin
    And user selects gender and communication checkbox for "<scenarioType>"
    And user enters address and selects car make for "<scenarioType>"
    And user accepts Privacy Policy based on "<scenarioType>" data
    When the user clicks the "Reset" button
    Then all entered data should be cleared and form returns to initial state

    Examples:
      | scenarioType |
      | all          |

  Scenario Outline: Reset after partial fill
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    When the user clicks the "Reset" button
    Then all entered data should be cleared and form returns to initial state

    Examples:
      | scenarioType |
      | partial      |

  Scenario Outline: Reset on empty form
    And test data for "<scenarioType>" is loaded from CSV
    When the user clicks the "Reset" button
    Then the form should remain empty and no error is shown

    Examples:
      | scenarioType |
      | empty        |
