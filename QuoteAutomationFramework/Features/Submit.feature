@Submit @Sanity @Regression

Feature: Submit Quote Functionality
  As a user
  I want to submit the quote form and see my submitted data summarized

  Background:
    Given the user is on the "Get a Quote" page

@Submit @Sanity @Regression
  Scenario Outline: Submit with mandatory fields
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    And user accepts Privacy Policy based on "<scenarioType>" data
    When the user clicks the "Submit" button
    Then the user should see "Submitted Application"
    Then the submitted application page should be displayed
    #And all entered details for "<scenarioType>" should be visible on the Submitted Application page
    And the submitted details should be stored in a notepad file
    And the Return button should be visible and navigates back to Get a Quote when clicked
    

    Examples:
      | scenarioType |
      | mandatory    |

@Submit @Regression

  Scenario Outline: Submit with all fields
    And test data for "<scenarioType>" is loaded from CSV
    And user enters username, email, password and confirmPassword for "<scenarioType>"
    And clicks on Name and navigates to subscreen
    And enters subscreen names and clicks Save for "<scenarioType>"
    And user fills phone number and date of birth for "<scenarioType>"
    And user selects Country of Origin
    And user selects gender and communication checkbox for "<scenarioType>"
    And user enters address and selects car make for "<scenarioType>"
    And user fills additional information in iframe for "<scenarioType>"
    And user uploads attachment file for "<scenarioType>"
    And user accepts Privacy Policy based on "<scenarioType>" data
    When the user clicks the "Submit" button
    Then the submitted application page should be displayed
    And the submitted details should be stored in a notepad file
    And the Return button should be visible and navigates back to Get a Quote when clicked
    

    Examples:
      | scenarioType |
      | all          |

@Submit @Regression
  Scenario Outline: Submit without mandatory fields
    And test data for "<scenarioType>" is loaded from CSV
    When the user clicks the "Submit" button
    Then validation errors should be shown for missing mandatory fields

    Examples:
      | scenarioType |
      | empty        |
