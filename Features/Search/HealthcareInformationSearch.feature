Feature: HealthcareInformationSearch

As a visitor to the healthcare website
I want to search for healthcare information
So that I can find relevant services and guidance

Background: Access the healthcare website
    Given the user is on the healthcare website
    And the user has declined optional cookies

@criticalPath
@smoke
Scenario Outline: Find healthcare information by keyword
    When the user searches for "<Keyword>"
    Then matching search results should be displayed
    And the search field should retain "<Keyword>"
    And every result on the first page should contain a link

Examples:
    | Keyword    |
    | Cardiology |
    | Diabetes   |
    | Pharmacy   |
    | Cardology  |

@regression
Scenario: Search for a keyword with no matching results
    When the user searches for "Sasidhar"
    Then the user should see that no pages or files were found

@regression
Scenario: View suggestions after an empty search
    When the user searches without entering a keyword
    Then the suggestions heading should read "You might also be interested in..."

@regression
Scenario: Open a service page from the search results
    When the user searches for "Cardiology"
    And the user selects the result matching the keyword
    Then the Cardiology page should be displayed