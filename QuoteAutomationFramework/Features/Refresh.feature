@Refresh @Sanity @Regression
Feature: Refresh Button Functionality
  As a user
  I want the Refresh button to clear data and reload the form

  Background:
    Given the user is on the "Get a Quote" page

@Refresh @Sanity @Regression
  Scenario Outline:TC1_Refresh clears all data after filling mandatory fields
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    And user accepts Privacy Policy based on "<scenarioType>" data
    When the user clicks the "Refresh" button
    Then all entered data should be cleared and page reloads successfully

    Examples:
      | scenarioType |
      | mandatory    |

 @Refresh @Regression
   Scenario Outline:TC2_Refresh clears all data after filling all fields
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    And user fills phone number and date of birth for "<scenarioType>"
    And user selects Country of Origin
    And user selects gender and communication checkbox for "<scenarioType>"
    And user enters address and selects car make for "<scenarioType>"
    And user accepts Privacy Policy based on "<scenarioType>" data
    When the user clicks the "Refresh" button
    Then all entered data should be cleared and page reloads successfully

    Examples:
      | scenarioType |
      | all          |

@Refresh @Regression
  Scenario Outline:TC3_Refresh clears data after filling few fields
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    When the user clicks the "Refresh" button
    Then all entered data should be cleared and page reloads successfully

    Examples:
      | scenarioType |
      | partial      |

@Refresh @Regression
  Scenario Outline:TC4_Refresh on empty form
    And test data for "<scenarioType>" is loaded from CSV
    When the user clicks the "Refresh" button
    Then the form should remain empty and page reloads without error

    Examples:
      | scenarioType |
      | empty        |
