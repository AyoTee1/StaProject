Feature: Products

  Scenario: Verify and validate the price of iPhone 13 Pro
    When I search for products matching "iPhone 13 Pro"
    Then the response status code should be 200
    And the product "iPhone 13 Pro" should have a price of 1099.99

  Scenario: Retrieve the 15th product using pagination
    When I retrieve product number 15 using pagination selecting "id,title,price"
    Then the response status code should be 200
    And the response should contain only 1 product
    And the paginated product should have id 15, title "Wooden Bathroom Sink With Mirror" and price 799.99

  Scenario: Update the title of product 121
    When I update the title of product 121 to "Updated Product Title"
    Then the response status code should be 200
    And the updated product 121 should have the title "Updated Product Title"
