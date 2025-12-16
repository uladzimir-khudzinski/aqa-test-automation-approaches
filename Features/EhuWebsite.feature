Feature: Ehu Website

@navigation
Scenario: Verify navigation to the About EHU page
    Given I am on the EHU home page
    When I navigate to the About page
    Then I should be on the About page

@search
Scenario: Verify search functionality
    Given I am on the EHU home page
    When I search for "study programs"
    Then the search results page URL should contain the query

@language
Scenario Outline: Verify language change
    Given I am on the EHU home page
    When I change the language to "<language>"
    Then the URL should correspond to the "<language>" version of the site

    Examples:
    | language |
    | lt       |
    | be       |
    | ru       |

@contacts
Scenario: Verify contact section elements
    Given I am on the Contact Us page
    Then all contact elements should be visible
