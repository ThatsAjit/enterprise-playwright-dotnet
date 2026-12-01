using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace OrangeHrmTests.Pages;

/// <summary>
/// Common behaviour of OrangeHRM list screens (employee list, system users): a filter form with
/// Search/Reset, a "(N) Records Found" summary and a table of rows.
/// </summary>
public abstract class RecordListPage : AppPage
{
    protected RecordListPage(IPage page) : base(page)
    {
    }

    private ILocator Records => Page.Locator(".orangehrm-horizontal-padding span.oxd-text").First;
    public ILocator Rows => Page.Locator(".oxd-table-body .oxd-table-row");
    private ILocator SearchButton => Page.GetByRole(AriaRole.Button, new() { Name = "Search", Exact = true });
    private ILocator TopTabs => Page.Locator(".oxd-topbar-body-nav-tab");

    public virtual async Task<RecordListPage> WaitForLoadAsync()
    {
        await Records.WaitForAsync();
        await WaitForSpinnerToGoAsync();
        return this;
    }

    /// <summary>e.g. "(286) Records Found", "(1) Record Found" or "No Records Found".</summary>
    public async Task<string> RecordsTextAsync() => (await Records.InnerTextAsync()).Trim();

    public async Task<int> RecordCountAsync()
    {
        var t = await RecordsTextAsync();
        return t.StartsWith("No") ? 0 : int.Parse(new string(t.Where(char.IsDigit).ToArray()));
    }

    public Task<int> RowCountAsync() => Rows.CountAsync();

    /// <summary>Cell texts of a row; OrangeHRM prefixes each cell with its column name on narrow layouts, so only the value is kept.</summary>
    public async Task<IReadOnlyList<string>> RowAsync(int index)
    {
        var cells = await Rows.Nth(index).Locator(".oxd-table-cell").AllInnerTextsAsync();
        return cells.Select(c => c.Trim().Split('\n').Last().Trim()).ToList();
    }

    public async Task<IReadOnlyList<string>> TopTabsAsync() =>
        (await TopTabs.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();

    public async Task OpenTabAsync(string name)
    {
        await Page.Locator(".oxd-topbar-body-nav-tab-item").Filter(new() { HasText = name }).First.ClickAsync();
        await WaitForSpinnerToGoAsync();
    }

    protected async Task FilterAndSearchAsync(string label, string value)
    {
        var before = await RecordsTextAsync();
        await InputUnderLabel(label).FillAsync(value);
        await SearchButton.ClickAsync();
        await WaitForSpinnerToGoAsync();
        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline && await RecordsTextAsync() == before && await RecordCountAsync() > 1)
        {
            await Task.Delay(250);
        }
    }
}
