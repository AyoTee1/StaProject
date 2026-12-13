Feature: Auth
Authenticate against DummyJSON and validate the current user

Scenario: Authenticate the user and store the access token
    When I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And an access token should be stored in the scenario context

Scenario: Validate the id, first name and last name of the current authenticated user
    Given I am authenticated as "emilys" with password "emilyspass"
    When I request the current authenticated user
    Then the response status code should be 200
    And the current user id should be 1
    And the current user first name should be "Emily"
    And the current user last name should be "Johnson"