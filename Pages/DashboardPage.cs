using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>Dashboard (/web/index.php/dashboard/index), the landing page after login.</summary>
public class DashboardPage : AppPage
{
    public DashboardPage(IPage page) : base(page)
    {
    }

    public async Task<DashboardPage> WaitForLoadAsync()
    {
        await Page.WaitForURLAsync("**/dashboard/**");
        await Page.Locator(".oxd-topbar-header-breadcrumb h6").First.WaitForAsync();
        return this;
    }
}
