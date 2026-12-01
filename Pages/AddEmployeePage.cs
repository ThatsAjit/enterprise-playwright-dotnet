using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>PIM > Add Employee (/web/index.php/pim/addEmployee).</summary>
public class AddEmployeePage : AppPage
{
    public AddEmployeePage(IPage page) : base(page)
    {
    }

    private ILocator FirstName => Page.Locator("input[name='firstName']");
    private ILocator LastName => Page.Locator("input[name='lastName']");
    private ILocator SaveButton => Page.Locator("button[type='submit']");
    public ILocator Errors => Page.Locator(".oxd-input-field-error-message");

    public async Task<AddEmployeePage> WaitForLoadAsync()
    {
        await FirstName.WaitForAsync();
        await WaitForSpinnerToGoAsync();
        return this;
    }

    public Task SetFirstNameAsync(string firstName) => FirstName.FillAsync(firstName);

    public Task SetLastNameAsync(string lastName) => LastName.FillAsync(lastName);

    /// <summary>The id field is pre-filled by the app; replace it with ours.</summary>
    public Task SetEmployeeIdAsync(string employeeId) => InputUnderLabel("Employee Id").FillAsync(employeeId);

    public Task ClickSaveAsync() => SaveButton.ClickAsync();

    public async Task<PersonalDetailsPage> SaveAsync()
    {
        await ClickSaveAsync();
        return await new PersonalDetailsPage(Page).WaitForLoadAsync();
    }

    public async Task<IReadOnlyList<string>> ValidationErrorsAsync()
    {
        await Errors.First.WaitForAsync();
        return (await Errors.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    }
}
