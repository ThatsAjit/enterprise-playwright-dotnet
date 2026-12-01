using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>PIM > Employee List (/web/index.php/pim/viewEmployeeList).</summary>
public class EmployeeListPage : RecordListPage
{
    public EmployeeListPage(IPage page) : base(page)
    {
    }

    public new async Task<EmployeeListPage> WaitForLoadAsync()
    {
        await base.WaitForLoadAsync();
        return this;
    }

    public Task SearchByEmployeeIdAsync(string employeeId) => FilterAndSearchAsync("Employee Id", employeeId);

    public async Task<AddEmployeePage> ClickAddAsync()
    {
        // The button reads "+ Add" with an icon, so match by text rather than exact accessible name.
        await Page.Locator("button", new() { HasText = "Add" }).First.ClickAsync();
        return await new AddEmployeePage(Page).WaitForLoadAsync();
    }
}
