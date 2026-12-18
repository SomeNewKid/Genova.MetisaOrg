Feature: Get Missing

  Verify that a missing page works as expected

  Scenario: Access the Missing page
    Given I am a visitor to "www.metisa.com"
    When I request "/missing"
    Then the response status code should be 404
    And I should see "Metisa" in the response

  Scenario: Access a missing image
    Given I am a visitor to "www.metisa.com"
    When I request "/missing.png"
    Then the response status code should be 404

  Scenario: Access a missing image in a directory
    Given I am a visitor to "www.metisa.com"
    When I request "/images/missing.png"
    Then the response status code should be 404

