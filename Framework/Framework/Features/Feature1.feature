Feature: Add to cart



Scenario: Add to cart
	Given User is logged in to the application
	When Clicks on Add to cart on Sauce Labs Backpack item
	Then Verify that count is displayed near the cart icon