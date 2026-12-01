using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace OrangeHrmTests.Pages;

/// <summary>PIM > employee > Personal Details (/web/index.php/pim/viewPersonalDetails/empNumber/N), shown after Save.</summary>
public class PersonalDetailsPage : AppPage
{
    public PersonalDetailsPage(IPage page) : base(page)
    {
    }

    private ILocator Title => Page.Locator("h6", new() { HasText = "Personal Details" }).First;
    private ILocator EmployeeName => Page.Locator(".orangehrm-edit-employee-name h6");
    private ILocator FirstName => Page.Locator("input[name='firstName']");
    private ILocator LastName => Page.Locator("input[name='lastName']");

    public async Task<PersonalDetailsPage> WaitForLoadAsync()
    {
        await Page.WaitForURLAsync("**/viewPersonalDetails/**");
        await Title.WaitForAsync();
        await WaitForSpinnerToGoAsync();
        await Expect(FirstName).Not.ToHaveValueAsync("");
        return this;
    }

    public async Task<string> TitleAsync() => (await Title.InnerTextAsync()).Trim();

    public async Task<string> EmployeeNameAsync() => (await EmployeeName.InnerTextAsync()).Trim();

    public async Task<string> FirstNameAsync() => (await FirstName.InputValueAsync()).Trim();

    public async Task<string> LastNameAsync() => (await LastName.InputValueAsync()).Trim();
}
