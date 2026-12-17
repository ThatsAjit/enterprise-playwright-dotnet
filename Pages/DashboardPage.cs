using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>Dashboard (/web/index.php/dashboard/index), the landing page after login: widgets and Quick Launch.</summary>
public class DashboardPage : AppPage
{
    public DashboardPage(IPage page) : base(page)
    {
    }

    private ILocator WidgetNames => Page.Locator(".orangehrm-dashboard-widget-name");
    private ILocator QuickLaunch => Page.Locator("button.orangehrm-quick-launch-icon");

    public async Task<DashboardPage> WaitForLoadAsync()
    {
        await Page.WaitForURLAsync("**/dashboard/**");
        await Page.Locator(".oxd-topbar-header-breadcrumb h6").First.WaitForAsync();
        return this;
    }

    /// <summary>Widget titles; the widgets load one by one, so wait for the standard set.</summary>
    public async Task<IReadOnlyList<string>> WidgetNamesAsync()
    {
        await WidgetNames.Nth(5).WaitForAsync();
        return (await WidgetNames.AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();
    }

    /// <summary>Titles of the Quick Launch buttons, in display order.</summary>
    public async Task<IReadOnlyList<string>> QuickLaunchActionsAsync()
    {
        await QuickLaunch.First.WaitForAsync();
        var titles = new List<string>();
        for (var i = 0; i < await QuickLaunch.CountAsync(); i++)
        {
            titles.Add((await QuickLaunch.Nth(i).GetAttributeAsync("title") ?? "").Trim());
        }
        return titles;
    }

    public Task QuickLaunchAsync(string title) => Page.Locator($"button.orangehrm-quick-launch-icon[title='{title}']").ClickAsync();
}
