@pim
Feature: Employee management (PIM)
  As an HR administrator
  I want to add and find employees
  So that personnel records stay current

  Background:
    Given I am logged in with the demo account
    And I open the "PIM" module

  Scenario: Employee list shows existing records
    Then I am on the "PIM" page
    And the employee list reports at least 1 record
    And the employee list shows at least 1 row

  Scenario: Adding an employee opens their personal details
    When I add an employee with a unique name and id
    Then I am on the "Personal Details" page of the new employee
    And the personal details show the new employee's first and last name

  Scenario: A newly added employee can be found by employee id
    Given I add an employee with a unique name and id
    When I open the "PIM" module
    And I search the employee list by the new employee's id
    Then the employee list reports exactly 1 record
    And the first employee row shows the new employee's id and name

  Scenario: Searching for an unknown employee id finds nothing
    When I search the employee list by employee id "ZZ9999"
    Then the employee list reports no records

  Scenario: First and last name are required to add an employee
    When I open the "Add Employee" tab
    And I save the employee form without entering a name
    Then the employee form shows 2 "Required" errors
