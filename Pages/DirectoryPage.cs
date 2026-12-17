using Microsoft.Playwright;

namespace OrangeHrmTests.Pages;

/// <summary>Directory (/web/index.php/directory/viewDirectory): employee cards with a "(N) Records Found" summary.</summary>
public class DirectoryPage : AppPage
{
    public DirectoryPage(IPage page) : base(page)
    {
    }

    private ILocator Records => Page.Locator("span.oxd-text--span", new() { HasText = "Record" }).First;
    public ILocator Cards => Page.Locator(".orangehrm-directory-card");
    private ILocator CardNames => Page.Locator(".orangehrm-directory-card-header");

    public async Task<DirectoryPage> WaitForLoadAsync()
    {
        await Page.WaitForURLAsync("**/directory/**");
        await Records.WaitForAsync();
        await WaitForSpinnerToGoAsync();
        // Cards are fetched after the summary; wait for the first batch unless there is nothing to show.
        if (await RecordCountAsync() > 0)
        {
            await Cards.First.WaitForAsync();
        }
        return this;
    }

    /// <summary>e.g. "(120) Records Found" or "No Records Found".</summary>
    public async Task<string> RecordsTextAsync() => (await Records.InnerTextAsync()).Trim();

    public async Task<int> RecordCountAsync()
    {
        var t = await RecordsTextAsync();
        return t.StartsWith("No") ? 0 : int.Parse(new string(t.Where(char.IsDigit).ToArray()));
    }

    public Task<int> CardCountAsync() => Cards.CountAsync();

    public async Task<IReadOnlyList<string>> CardNamesAsync() =>
        (await CardNames.AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
}
