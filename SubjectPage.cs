using Microsoft.Playwright;

namespace OpenLibraryTests.Pages;

/// <summary>
/// Page Object for subject browsing pages.
/// URL pattern: /subjects/&lt;slug&gt;
/// </summary>
public class SubjectPage : BasePage
{
    public ILocator SubjectHeading => Page.Locator("h1.subject-name, h1").First;
    public ILocator WorkItems      => Page.Locator("li.searchResultItem, .work-entry, [class*='bookList'] li");
    public ILocator PaginationNext => Page.Locator("a.pagination-arrow[aria-label='Go to next page']").First;

    public SubjectPage(IPage page) : base(page) { }

    /// <summary>Navigate to a subject page by slug, e.g. "fantasy".</summary>
    public async Task GoToSubjectAsync(string slug) => await GoToAsync($"/subjects/{slug}");
}
