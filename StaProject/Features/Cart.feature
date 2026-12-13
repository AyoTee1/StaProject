Feature: Cart

  Scenario: Add 5 products to a cart and validate the total discounted percentage
    When I add the following products to a cart for user 1
      | ProductId | Quantity |
      | 1         | 1        |
      | 2         | 2        |
      | 3         | 3        |
      | 4         | 1        |
      | 5         | 2        |
    Then the response status code should be 201
    And the cart should contain 5 products
    And the total discounted percentage should be consistent with the cart totals

  Scenario: Delete a cart
    When I delete cart 1
    Then the response status code should be 200
    And the cart 1 should be marked as deleted
