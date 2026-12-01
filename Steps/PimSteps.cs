using NUnit.Framework;
using OrangeHrmTests.Pages;
using OrangeHrmTests.Support;
using Reqnroll;

namespace OrangeHrmTests.Steps;

[Binding]
public sealed class PimSteps
{
    private readonly ScenarioState _state;

    public PimSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I add an employee with a unique name and id")]
    [When("I add an employee with a unique name and id")]
    public async Task WhenIAddAnEmployeeWithAUniqueNameAndId()
    {
        var suffix = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000000L).ToString();
        var id = "BDD" + suffix[Math.Max(0, suffix.Length - 6)..];
        var firstName = "Bdd";
        var lastName = "Tester" + suffix;
        var form = await _state.RequireEmployees().ClickAddAsync();
        await form.SetFirstNameAsync(firstName);
        await form.SetLastNameAsync(lastName);
        await form.SetEmployeeIdAsync(id);
        _state.PersonalDetails = await form.SaveAsync();
        _state.NewEmployeeId = id;
        _state.NewFirstName = firstName;
        _state.NewLastName = lastName;
    }

    [When("I open the {string} tab")]
    public async Task WhenIOpenTheTab(string tab)
    {
        await _state.RequireEmployees().OpenTabAsync(tab);
        if (tab == "Add Employee")
        {
            _state.AddEmployee = await new AddEmployeePage(_state.Page).WaitForLoadAsync();
        }
    }

    [When("I save the employee form without entering a name")]
    public Task WhenISaveTheEmployeeFormWithoutEnteringAName() => _state.RequireAddEmployee().ClickSaveAsync();

    [When("I search the employee list by the new employee's id")]
    public Task WhenISearchTheEmployeeListByTheNewEmployeesId() =>
        _state.RequireEmployees().SearchByEmployeeIdAsync(_state.RequireNewEmployeeId());

    [When("I search the employee list by employee id {string}")]
    public Task WhenISearchTheEmployeeListByEmployeeId(string id) => _state.RequireEmployees().SearchByEmployeeIdAsync(id);

    [Then("the employee list reports at least {int} record")]
    public async Task ThenTheEmployeeListReportsAtLeastRecord(int min)
    {
        Assert.That(await _state.RequireEmployees().RecordCountAsync(), Is.GreaterThanOrEqualTo(min));
    }

    [Then("the employee list shows at least {int} row")]
    public async Task ThenTheEmployeeListShowsAtLeastRow(int min)
    {
        Assert.That(await _state.RequireEmployees().RowCountAsync(), Is.GreaterThanOrEqualTo(min));
    }

    [Then("the employee list reports exactly {int} record")]
    public async Task ThenTheEmployeeListReportsExactlyRecord(int count)
    {
        Assert.That(await _state.RequireEmployees().RecordCountAsync(), Is.EqualTo(count), await _state.RequireEmployees().RecordsTextAsync());
    }

    [Then("the employee list reports no records")]
    public async Task ThenTheEmployeeListReportsNoRecords()
    {
        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _state.RequireEmployees().RecordsTextAsync(), Is.EqualTo("No Records Found"));
            Assert.That(await _state.RequireEmployees().RowCountAsync(), Is.Zero, "Rows");
        });
    }

    [Then("the first employee row shows the new employee's id and name")]
    public async Task ThenTheFirstEmployeeRowShowsTheNewEmployeesIdAndName()
    {
        var row = await _state.RequireEmployees().RowAsync(0);
        Assert.Multiple(() =>
        {
            Assert.That(row, Does.Contain(_state.RequireNewEmployeeId()));
            Assert.That(row.Any(c => c.StartsWith(_state.NewFirstName!)), Is.True, $"First name in [{string.Join(" | ", row)}]");
            Assert.That(row, Does.Contain(_state.NewLastName));
        });
    }

    [Then("I am on the {string} page of the new employee")]
    public async Task ThenIAmOnThePageOfTheNewEmployee(string title)
    {
        Assert.That(await _state.RequirePersonalDetails().TitleAsync(), Is.EqualTo(title), "Page title");
        Assert.That(_state.Page.Url, Does.Contain("/viewPersonalDetails/"));
    }

    [Then("the personal details show the new employee's first and last name")]
    public async Task ThenThePersonalDetailsShowTheNewEmployeesFirstAndLastName()
    {
        var page = _state.RequirePersonalDetails();
        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await page.FirstNameAsync(), Is.EqualTo(_state.NewFirstName), "First name");
            Assert.That(await page.LastNameAsync(), Is.EqualTo(_state.NewLastName), "Last name");
            Assert.That(await page.EmployeeNameAsync(), Is.EqualTo($"{_state.NewFirstName} {_state.NewLastName}"), "Header name");
        });
    }

    [Then("the employee form shows {int} {string} errors")]
    public async Task ThenTheEmployeeFormShowsErrors(int count, string message)
    {
        var errors = await _state.RequireAddEmployee().ValidationErrorsAsync();
        Assert.That(errors.Count(e => e == message), Is.EqualTo(count), $"Errors: {string.Join(", ", errors)}");
    }
}
