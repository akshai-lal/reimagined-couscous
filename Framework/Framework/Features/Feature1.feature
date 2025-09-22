Feature: Login functionality

A short summary of the feature

Scenario: login funcationality
	Given User is logged in to the application with "<username" and "<password>"
	When Clicks on Add to cart on Sauce Labs Backpack item
	Then Verify that count is displayed near the cart icon

	Examples:
	| Username | password |
	|standard_user|secret_sauce|