using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>Admin > User Management > Users (/web/index.php/admin/viewSystemUsers).</summary>
public class UsersPage : RecordListPage
{
    public UsersPage(IPage page) : base(page)
    {
    }

    public new async Task<UsersPage> WaitForLoadAsync()
    {
        await base.WaitForLoadAsync();
        return this;
    }

    public Task SearchByUsernameAsync(string username) => FilterAndSearchAsync("Username", username);
}
