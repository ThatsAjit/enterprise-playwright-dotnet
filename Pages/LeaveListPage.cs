using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>Leave > Leave List (/web/index.php/leave/viewLeaveList), also reached from the dashboard's Quick Launch.</summary>
public class LeaveListPage : AppPage
{
    public LeaveListPage(IPage page) : base(page)
    {
    }

    private ILocator Title => Page.Locator(".oxd-table-filter-title");

    public async Task<LeaveListPage> WaitForLoadAsync()
    {
        await Page.WaitForURLAsync("**/leave/viewLeaveList**");
        await Title.WaitForAsync();
        await WaitForSpinnerToGoAsync();
        return this;
    }

    /// <summary>The filter card's title, "Leave List".</summary>
    public async Task<string> TitleAsync() => (await Title.InnerTextAsync()).Trim();
}
