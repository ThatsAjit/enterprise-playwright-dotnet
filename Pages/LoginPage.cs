using Microsoft.Playwright;
using OrangeHrmTests.Support;

namespace OrangeHrmTests.Pages;

/// <summary>OrangeHRM login page (/web/index.php/auth/login). The demo account is printed on the page itself.</summary>
public class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page)
    {
    }

    public ILocator Username => Page.Locator("input[name='username']");
    private ILocator Password => Page.Locator("input[name='password']");
    private ILocator LoginButton => Page.Locator("button[type='submit']");
    public ILocator Error => Page.Locator(".oxd-alert-content-text");
    private ILocator Hints => Page.Locator(".orangehrm-demo-credentials p, .orangehrm-login-form p");

    public async Task<LoginPage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/web/index.php/auth/login");
        return await WaitForLoadAsync();
    }

    public async Task<LoginPage> WaitForLoadAsync()
    {
        await Username.WaitForAsync();
        return this;
    }

    public Task<bool> IsDisplayedAsync() => Username.IsVisibleAsync();

    public async Task<IReadOnlyList<string>> HintsAsync() =>
        (await Hints.AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

    /// <summary>Submits the form; the caller decides whether to expect the dashboard or an error.</summary>
    public async Task LoginAsync(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<DashboardPage> LoginExpectingSuccessAsync(string username, string password)
    {
        await LoginAsync(username, password);
        return await new DashboardPage(Page).WaitForLoadAsync();
    }

    public async Task<string> ErrorMessageAsync() => (await Error.InnerTextAsync()).Trim();
}
