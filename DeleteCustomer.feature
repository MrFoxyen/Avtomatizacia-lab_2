Feature: Delete Customer
  As a Bank Manager
  I want to delete a customer
  So that the customer is removed from the system

  Scenario: Delete Dumbledore from Customers list
    Given I am on the login page
    When I login as a bank manager
    And I open the Customers tab
    And I delete customer "Dumbledore"
    Then the customer "Dumbledore" should be removed from the list
