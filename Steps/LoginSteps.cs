using NUnit.Framework;
using OrangeHrmTests.Pages;
using OrangeHrmTests.Support;
using Reqnroll;

namespace OrangeHrmTests.Steps;

[Binding]
public sealed class LoginSteps
{
    private readonly ScenarioState _state;

    public LoginSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open OrangeHRM")]
    public async Task GivenIOpenOrangeHrm()
    {
        _state.Login = await new LoginPage(_state.Page).OpenAsync();
    }

    [When("I log in with the demo account")]
    public async Task WhenILogInWithTheDemoAccount()
    {
        _state.App = await _state.RequireLogin().LoginExpectingSuccessAsync(TestConfig.DemoUsername, TestConfig.DemoPassword);
    }

    [When("I log in as {string} with password {string}")]
    public Task WhenILogInAsWithPassword(string username, string password) =>
        _state.RequireLogin().LoginAsync(username, password);

    [Given("I am logged in with the demo account")]
    public async Task GivenIAmLoggedInWithTheDemoAccount()
    {
        await GivenIOpenOrangeHrm();
        await WhenILogInWithTheDemoAccount();
    }

    [Given("I open the {string} module")]
    [When("I open the {string} module")]
    public async Task WhenIOpenTheModule(string module)
    {
        await _state.RequireApp().OpenModuleAsync(module);
        switch (module)
        {
            case "PIM":
                _state.Employees = await new EmployeeListPage(_state.Page).WaitForLoadAsync();
                break;
            case "Admin":
                _state.Users = await new UsersPage(_state.Page).WaitForLoadAsync();
                break;
            case "Directory":
                _state.Directory = await new DirectoryPage(_state.Page).WaitForLoadAsync();
                break;
            case "My Info":
                _state.PersonalDetails = await new PersonalDetailsPage(_state.Page).WaitForLoadAsync();
                break;
            case "Dashboard":
                _state.App = await new DashboardPage(_state.Page).WaitForLoadAsync();
                break;
            default:
                throw new ArgumentException($"No page object for module {module}");
        }
    }

    [When("I log out")]
    public async Task WhenILogOut()
    {
        _state.Login = await _state.RequireApp().LogoutAsync();
    }

    [Then("the login page shows the hint {string}")]
    public async Task ThenTheLoginPageShowsTheHint(string hint)
    {
        Assert.That(await _state.RequireLogin().HintsAsync(), Does.Contain(hint));
    }

    [Then("I see the login error {string}")]
    public async Task ThenISeeTheLoginError(string error)
    {
        Assert.That(await _state.RequireLogin().ErrorMessageAsync(), Is.EqualTo(error), "Login error");
    }

    [Then("I am on the login page")]
    public async Task ThenIAmOnTheLoginPage()
    {
        var login = await new LoginPage(_state.Page).WaitForLoadAsync();
        Assert.That(await login.IsDisplayedAsync(), Is.True, "Login form is shown");
        Assert.That(_state.Page.Url, Does.Contain("/auth/login"));
    }

    [Then("I am on the {string} page")]
    public async Task ThenIAmOnThePage(string breadcrumb)
    {
        Assert.That(await _state.RequireApp().BreadcrumbAsync(), Is.EqualTo(breadcrumb), "Breadcrumb");
    }

    [Then("the main menu includes:")]
    public async Task ThenTheMainMenuIncludes(DataTable table)
    {
        var menu = await _state.RequireApp().MenuItemsAsync();
        foreach (var item in ScenarioState.Column(table))
        {
            Assert.That(menu, Does.Contain(item));
        }
    }
}
