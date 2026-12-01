using NUnit.Framework;
using OrangeHrmTests.Support;
using Reqnroll;

namespace OrangeHrmTests.Steps;

[Binding]
public sealed class AdminSteps
{
    private readonly ScenarioState _state;

    public AdminSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I search the user list by username {string}")]
    public Task WhenISearchTheUserListByUsername(string username) => _state.RequireUsers().SearchByUsernameAsync(username);

    [Then("the user list reports at least {int} record")]
    public async Task ThenTheUserListReportsAtLeastRecord(int min)
    {
        Assert.That(await _state.RequireUsers().RecordCountAsync(), Is.GreaterThanOrEqualTo(min));
    }

    [Then("the user list reports exactly {int} record")]
    public async Task ThenTheUserListReportsExactlyRecord(int count)
    {
        Assert.That(await _state.RequireUsers().RecordCountAsync(), Is.EqualTo(count), await _state.RequireUsers().RecordsTextAsync());
    }

    [Then("the user list reports no records")]
    public async Task ThenTheUserListReportsNoRecords()
    {
        Assert.That(await _state.RequireUsers().RecordsTextAsync(), Is.EqualTo("No Records Found"));
    }

    [Then("the admin tabs include:")]
    public async Task ThenTheAdminTabsInclude(DataTable table)
    {
        var tabs = await _state.RequireUsers().TopTabsAsync();
        foreach (var tab in ScenarioState.Column(table))
        {
            Assert.That(tabs, Does.Contain(tab));
        }
    }

    [Then("the first user row shows username {string} with role {string} and status {string}")]
    public async Task ThenTheFirstUserRowShows(string username, string role, string status)
    {
        var row = await _state.RequireUsers().RowAsync(0);
        Assert.Multiple(() =>
        {
            Assert.That(row, Does.Contain(username));
            Assert.That(row, Does.Contain(role));
            Assert.That(row, Does.Contain(status));
        });
    }
}
