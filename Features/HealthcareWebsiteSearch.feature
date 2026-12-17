Feature: HealthCareWebsiteSearch
As a visitor to the healthcare website
I want to search for healthcare information
So that I can find relevant services and guidance

Background: Initialize the NHS healthcare website
    Given the user navigates to the healthcare website
    And user declined the cookies

@criticalPath
@smoke
Scenario Outline: Search for healthcare information
    When the user searches for "<SearchText>"
    Then search results should be displayed
    And the search input should contain "<SearchText>"
    And all search results on the first page should contain links

Examples:
    | SearchText |
    | Cardiology |
    | Diabetes   |
    | Pharmacy   |

@regression
Scenario: Search for an unknown healthcare topic
    When the user searches for "Cardology"
    Then a no results message should be displayed

@regression
Scenario: Search functionality with an empty search input
    When the user performs a search without entering any search text
    Then the "You might also be interested in..." suggestions should be displayed

@regression
Scenario: Navigate to a search result
    When the user searches for "Cardiology"
    And the user selects the first search result
    Then the selected healthcare information should be displayed