using Microsoft.Playwright;

namespace OpenLibraryTests.Pages;

/// <summary>
/// Page Object for individual book/work detail pages.
/// URL patterns:
///   /works/OL&lt;n&gt;W  — canonical Works page
///   /books/OL&lt;n&gt;M  — specific Edition page
/// </summary>
public class BookDetailPage : BasePage
{
    public ILocator BookTitle          => Page.Locator("h1.work-title, h1[itemprop='name'], h1").First;
    public ILocator AuthorLinks => Page.Locator("a[itemprop='author']");
    public ILocator CoverImage         => Page.Locator("img.bookcover, .cover-holder img, img[src*='covers']").First;
    public ILocator SubjectLinks       => Page.Locator(".subjects a, [class*='subject'] a");
    public ILocator DescriptionSection => Page.Locator("#about, .book-description, [itemprop='description']");
    public ILocator NotFoundMessage    => Page.Locator(".notFound, h1:has-text(\"Couldn't find\"), .error-page");

    public BookDetailPage(IPage page) : base(page) { }

    /// <summary>Navigate to a Works page by Open Library ID, e.g. "OL45804W".</summary>
    public async Task GoToWorkAsync(string olid)   => await GoToAsync($"/works/{olid}");

    /// <summary>Navigate to an Edition page by Open Library ID, e.g. "OL7353617M".</summary>
    public async Task GoToEditionAsync(string olid) => await GoToAsync($"/books/{olid}");

    public async Task<string> GetTitleTextAsync()
    {
        var text = await BookTitle.TextContentAsync();
        return text?.Trim() ?? string.Empty;
    }

    public async Task<int> GetAuthorCountAsync()  => await AuthorLinks.CountAsync();
    public async Task<int> GetSubjectCountAsync() => await SubjectLinks.CountAsync();
}
