Feature: Get Hello Missing

  Verify that a missing Hello page works as expected

  Scenario: Access the English Hello Context page
    Given I am a visitor to "www.metisa.org"
    When I request "/hello/missing"
    Then the response status code should be 404
