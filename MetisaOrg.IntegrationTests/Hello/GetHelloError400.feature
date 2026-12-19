Feature: Get Hello Error400

  Verify that the Hello Error-400 page works

  Scenario: Access the Hello Error-400 page
    Given I am a visitor to "www.metisa.org"
    When I request "/hello/error-400"
    Then the response status code should be 400
    And I should see "Bad request" in the response
    And I should see "understand your request" in the response
