Feature: Users

  Scenario: Verify and validate how many users have red hair
    When I retrieve all users
    Then the response status code should be 200
    When I filter users by "hair.color" with value "Red"
    Then the response status code should be 200
    And the number of users with "Red" hair should match the filtered total

  Scenario: Add a new user
    When I add a new user with the following details
      | FirstName | LastName | Age | Gender | HairColor | HairType | Street         | City    | State   | StateCode | PostalCode | Country       | Lat       | Lng         |
      | Jane      | Tester   |  29 | female | Red       | Curly    | 12 Baker Court | Phoenix | Arizona | AZ        |      85001 | United States | 33.448376 | -112.074036 |
    Then the response status code should be 201
    And the created user should have an id assigned
    And the created user should match the request
