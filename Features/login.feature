@login
Feature: Login
  As an HR administrator
  I want to sign in to OrangeHRM
  So that I can manage the organisation

  Scenario: Login page shows the demo account hint
    Given I open OrangeHRM
    Then the login page shows the hint "Username : Admin"
    And the login page shows the hint "Password : admin123"

  Scenario: Logging in with the demo account opens the dashboard
    Given I open OrangeHRM
    When I log in with the demo account
    Then I am on the "Dashboard" page
    And the main menu includes:
      | Admin       |
      | PIM         |
      | Leave       |
      | Time        |
      | Recruitment |
      | Directory   |

  Scenario: Logging in with wrong credentials shows an error
    Given I open OrangeHRM
    When I log in as "Admin" with password "wrong-password"
    Then I see the login error "Invalid credentials"
    And I am on the login page

  Scenario: Logout returns to the login page
    Given I am logged in with the demo account
    When I log out
    Then I am on the login page
