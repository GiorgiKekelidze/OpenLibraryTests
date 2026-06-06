using Microsoft.Playwright;

namespace OpenLibraryTests.Pages;

/// <summary>
/// Page Object for OpenLibrary's search bar and results list.
/// URL pattern: /search?q=&lt;query&gt;&amp;page=&lt;n&gt;
/// </summary>
public class SearchPage : BasePage
{
    // ── Locators ────────────────────────────────────────────────────────────
    public ILocator SearchInput    => Page.Locator("input[name='q']").First;
    public ILocator SearchButton   => Page.Locator("button[type='submit'], input[type='submit']").First;
    public ILocator ResultItems    => Page.Locator("li.searchResultItem");
    public ILocator PaginationNext => Page.Locator("a[href*='page=2']");
    public ILocator PaginationPrev => Page.Locator("a.ChoosePage__btn--prev, a[rel='prev']");

    public SearchPage(IPage page) : base(page) { }

    // ── Actions ──────────────────────────────────────────────────────────────

    /// <summary>Navigate to the home page and submit a search query.</summary>
    public async Task SearchForAsync(string query)
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
        await SearchInput.FillAsync(query);
        await Page.RunAndWaitForNavigationAsync(
            async () => await SearchButton.ClickAsync(),
            new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
    }

    /// <summary>
    /// Navigate directly to the search results URL — useful for pagination
    /// tests without needing to click through pages.
    /// </summary>
    public async Task GoToSearchResultsAsync(string query, int page = 1)
    {
        await Page.GotoAsync(
            $"https://openlibrary.org/search?q={Uri.EscapeDataString(query)}&page={page}",
            new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });

    }

    /// <summary>Count of result cards visible on the current page.</summary>
    public async Task<int> GetResultCountAsync() => await ResultItems.CountAsync();

    /// <summary>Clicks the first result card and returns the new URL.</summary>
    public async Task<string> ClickFirstResultAsync()
    {
        var firstLink = ResultItems.First.Locator("a").First;
        await Task.WhenAll(
            Page.WaitForNavigationAsync(new() { WaitUntil = WaitUntilState.DOMContentLoaded }),
            firstLink.ClickAsync()
        );
        return Page.Url;
    }

    /// <summary>Returns the trimmed title text of the first result card.</summary>
    public async Task<string> GetFirstResultTitleAsync()
    {
        var titleLocator = ResultItems.First.Locator("h3");
        var text = await titleLocator.TextContentAsync();
        return text?.Trim() ?? string.Empty;
    }
}
