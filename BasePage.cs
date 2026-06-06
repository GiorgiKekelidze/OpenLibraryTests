using Microsoft.Playwright;

namespace OpenLibraryTests.Pages;

/// <summary>
/// Base class for all Page Object Model classes.
/// Holds the <see cref="IPage"/> reference and provides shared helpers.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    /// <summary>Navigate to a path relative to https://openlibrary.org</summary>
    public async Task GoToAsync(string path)
    {
        await Page.GotoAsync($"https://openlibrary.org{path}",
            new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
    }

    /// <summary>Returns the browser tab title.</summary>
    public async Task<string> GetTitleAsync() => await Page.TitleAsync();
}
