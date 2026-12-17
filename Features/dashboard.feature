@dashboard
Feature: Dashboard, directory and My Info
  As a signed-in user
  I want the dashboard shortcuts, the employee directory and my own record
  So that I can reach everyday tasks quickly

  Background:
    Given I am logged in with the demo account

  Scenario: The dashboard shows the standard widgets
    Then I am on the "Dashboard" page
    And the dashboard widgets include:
      | Time at Work                      |
      | My Actions                        |
      | Quick Launch                      |
      | Buzz Latest Posts                 |
      | Employee Distribution by Sub Unit |
      | Employee Distribution by Location |

  Scenario: Quick Launch offers the leave and time shortcuts
    Then the quick launch actions are:
      | Assign Leave |
      | Leave List   |
      | Timesheets   |
      | Apply Leave  |
      | My Leave     |
      | My Timesheet |

  Scenario: The Leave List shortcut opens the leave list
    When I use the "Leave List" quick launch action
    Then I am on the "Leave" page
    And the leave list is shown with the title "Leave List"

  Scenario: The directory lists employees as cards
    When I open the "Directory" module
    Then I am on the "Directory" page
    And the directory reports at least 1 record
    And the directory shows at least 1 employee card
    And every directory card shows an employee name

  Scenario: My Info opens the signed-in user's personal details
    When I open the "My Info" module
    Then I am on the "PIM" page
    And the personal details title is "Personal Details"
    And the personal details show a first name
