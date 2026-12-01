@admin
Feature: User management (Admin)
  As a system administrator
  I want to review system user accounts
  So that access stays under control

  Background:
    Given I am logged in with the demo account
    And I open the "Admin" module

  Scenario: User management lists system users
    Then I am on the "Admin" page
    And the user list reports at least 1 record
    And the admin tabs include:
      | User Management |
      | Job             |
      | Organization    |

  Scenario: The Admin account can be found by username
    When I search the user list by username "Admin"
    Then the user list reports exactly 1 record
    And the first user row shows username "Admin" with role "Admin" and status "Enabled"

  Scenario: Searching for an unknown username finds nothing
    When I search the user list by username "no-such-user-bdd"
    Then the user list reports no records
