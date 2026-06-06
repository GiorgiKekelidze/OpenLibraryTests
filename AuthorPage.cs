using Microsoft.Playwright;

namespace OpenLibraryTests.Pages;

/// <summary>
/// Page Object for author profile pages.
/// URL pattern: /authors/OL&lt;n&gt;A
/// </summary>
public class AuthorPage : BasePage
{
    public ILocator AuthorName        => Page.Locator("h1.author-name, h1[itemprop='name'], h1").First;
    public ILocator WorkItems         => Page.Locator("li.searchResultItem, .work-entry");
    public ILocator BiographySection => Page.Locator("div[itemprop='description']");
    public ILocator PaginationNext => Page.Locator("a.pagination-arrow[aria-label='Go to next page']").First;

    public AuthorPage(IPage page) : base(page) { }

    /// <summary>Navigate to an author page by Open Library ID, e.g. "OL22098A".</summary>
    public async Task GoToAuthorAsync(string olid) => await GoToAsync($"/authors/{olid}");

    public async Task<string> GetAuthorNameAsync()
    {
        var text = await AuthorName.TextContentAsync();
        return text?.Trim() ?? string.Empty;
    }

    public async Task<int> GetWorkCountAsync() => await WorkItems.CountAsync();
}
