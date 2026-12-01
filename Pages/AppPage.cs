using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace OrangeHrmTests.Pages;

/// <summary>Shared chrome of every signed-in OrangeHRM page: top bar breadcrumb, left main menu, user dropdown.</summary>
public abstract class AppPage : BasePage
{
    protected AppPage(IPage page) : base(page)
    {
    }

    private ILocator Breadcrumb => Page.Locator(".oxd-topbar-header-breadcrumb h6").First;
    private ILocator MenuItems => Page.Locator(".oxd-main-menu-item");
    private ILocator UserDropdown => Page.Locator(".oxd-userdropdown-tab");
    private ILocator Spinner => Page.Locator(".oxd-loading-spinner");

    /// <summary>First breadcrumb entry, e.g. "Dashboard", "PIM", "Admin".</summary>
    public async Task<string> BreadcrumbAsync() => (await Breadcrumb.InnerTextAsync()).Trim();

    public async Task<IReadOnlyList<string>> MenuItemsAsync() =>
        (await MenuItems.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task OpenModuleAsync(string name)
    {
        await MenuItems.Filter(new() { HasText = name }).First.ClickAsync();
        await WaitForSpinnerToGoAsync();
    }

    public async Task<LoginPage> LogoutAsync()
    {
        await UserDropdown.ClickAsync();
        await Page.GetByRole(AriaRole.Menuitem, new() { Name = "Logout" }).ClickAsync();
        return await new LoginPage(Page).WaitForLoadAsync();
    }

    protected Task WaitForSpinnerToGoAsync() => Expect(Spinner).ToHaveCountAsync(0);

    /// <summary>OrangeHRM inputs have no ids; find the input under its label text.</summary>
    protected ILocator InputUnderLabel(string label) =>
        Page.Locator(".oxd-input-group").Filter(new() { Has = Page.Locator("label", new() { HasText = label }) }).Locator("input").First;
}
