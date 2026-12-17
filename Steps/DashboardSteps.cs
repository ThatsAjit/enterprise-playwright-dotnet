using NUnit.Framework;
using OrangeHrmTests.Pages;
using OrangeHrmTests.Support;
using Reqnroll;

namespace OrangeHrmTests.Steps;

/// <summary>Dashboard widgets and Quick Launch, the employee directory and the signed-in user's own record.</summary>
[Binding]
public sealed class DashboardSteps
{
    private readonly ScenarioState _state;

    public DashboardSteps(ScenarioState state)
    {
        _state = state;
    }

    private Task<DashboardPage> DashboardAsync() => new DashboardPage(_state.Page).WaitForLoadAsync();

    [When("I use the {string} quick launch action")]
    public async Task WhenIUseTheQuickLaunchAction(string title)
    {
        await (await DashboardAsync()).QuickLaunchAsync(title);
        if (title == "Leave List")
        {
            _state.LeaveList = await new LeaveListPage(_state.Page).WaitForLoadAsync();
        }
    }

    [Then("the dashboard widgets include:")]
    public async Task ThenTheDashboardWidgetsInclude(DataTable table)
    {
        var widgets = await (await DashboardAsync()).WidgetNamesAsync();
        foreach (var widget in ScenarioState.Column(table))
        {
            Assert.That(widgets, Does.Contain(widget));
        }
    }

    [Then("the quick launch actions are:")]
    public async Task ThenTheQuickLaunchActionsAre(DataTable table)
    {
        Assert.That(await (await DashboardAsync()).QuickLaunchActionsAsync(), Is.EqualTo(ScenarioState.Column(table)), "Quick Launch actions");
    }

    [Then("the leave list is shown with the title {string}")]
    public async Task ThenTheLeaveListIsShownWithTheTitle(string title)
    {
        Assert.That(await _state.RequireLeaveList().TitleAsync(), Is.EqualTo(title), "Leave list title");
        Assert.That(_state.Page.Url, Does.Contain("/leave/viewLeaveList"));
    }

    [Then("the directory reports at least {int} record")]
    public async Task ThenTheDirectoryReportsAtLeastRecord(int min)
    {
        Assert.That(await _state.RequireDirectory().RecordCountAsync(), Is.GreaterThanOrEqualTo(min), await _state.RequireDirectory().RecordsTextAsync());
    }

    [Then("the directory shows at least {int} employee card")]
    public async Task ThenTheDirectoryShowsAtLeastEmployeeCard(int min)
    {
        Assert.That(await _state.RequireDirectory().CardCountAsync(), Is.GreaterThanOrEqualTo(min));
    }

    [Then("every directory card shows an employee name")]
    public async Task ThenEveryDirectoryCardShowsAnEmployeeName()
    {
        var names = await _state.RequireDirectory().CardNamesAsync();
        Assert.That(names, Is.Not.Empty, "No cards");
        Assert.That(names, Has.All.Not.Empty, "Blank names");
    }

    [Then("the personal details title is {string}")]
    public async Task ThenThePersonalDetailsTitleIs(string title)
    {
        Assert.That(await _state.RequirePersonalDetails().TitleAsync(), Is.EqualTo(title), "Page title");
    }

    [Then("the personal details show a first name")]
    public async Task ThenThePersonalDetailsShowAFirstName()
    {
        Assert.That(await _state.RequirePersonalDetails().FirstNameAsync(), Is.Not.Empty, "First name is blank");
    }
}
