# OrangeHRM Enterprise UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public OrangeHRM open-source demo, an
enterprise HR management system:
[opensource-demo.orangehrmlive.com](https://opensource-demo.orangehrmlive.com/web/index.php/auth/login).
Covers login and logout, the main navigation, the PIM employee list (add, search by id, required
fields) and the Admin user management list (search by username).

The demo account (Admin / admin123) is printed on the app's own login page and is kept in
`appsettings.json` (`DemoUsername`, `DemoPassword`, overridable by `DEMO_USERNAME` /
`DEMO_PASSWORD`). It is not a secret.

Scenarios are written in Gherkin under `Features/`. Step definitions drive Page Objects (a shared
`AppPage` for the signed-in chrome, a `RecordListPage` base for list screens), and a per-scenario
`ScenarioState` (Reqnroll context injection) carries state. Reqnroll is the open-source successor of
SpecFlow with the same bindings and project model. One browser is launched per test run and every
scenario gets its own browser context.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `enterprise-selenium-java` repository.

Notes on the app:

- It is a shared public demo that other people use at the same time and that is reset periodically,
  so scenarios create their own uniquely named employees and never depend on existing records
  beyond "at least one".
- OrangeHRM inputs have no ids; filter inputs are located under their label text.
- The demo can be slow, so timeouts are 30 seconds and list screens wait for the loading spinner to go.

## Features and scenarios (17)

| Feature (tag) | Scenario |
|---|---|
| login (`@login`) | Login page shows the demo account hint |
| login | Logging in with the demo account opens the dashboard |
| login | Logging in with wrong credentials shows an error |
| login | Logout returns to the login page |
| pim (`@pim`) | Employee list shows existing records |
| pim | Adding an employee opens their personal details |
| pim | A newly added employee can be found by employee id |
| pim | Searching for an unknown employee id finds nothing |
| pim | First and last name are required to add an employee |
| admin (`@admin`) | User management lists system users |
| admin | The Admin account can be found by username |
| admin | Searching for an unknown username finds nothing |
| dashboard (`@dashboard`) | The dashboard shows the standard widgets |
| dashboard | Quick Launch offers the leave and time shortcuts |
| dashboard | The Leave List shortcut opens the leave list |
| dashboard | The directory lists employees as cards |
| dashboard | My Info opens the signed-in user's personal details |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=pim"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://opensource-demo.orangehrmlive.com` |
| Demo account | `DEMO_USERNAME` / `DEMO_PASSWORD` | the published demo account |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
OrangeHrmTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  login, pim, admin
Steps/                     LoginSteps, PimSteps, AdminSteps
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps, table helper
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, LoginPage, AppPage, DashboardPage, RecordListPage,
                           EmployeeListPage, AddEmployeePage, PersonalDetailsPage, UsersPage
```
