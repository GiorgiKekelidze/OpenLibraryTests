using Microsoft.Playwright;
using NUnit.Framework;
using OpenLibraryTests.Pages;

namespace OpenLibraryTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class BookDetailTests : PlaywrightTestBase
{
    // ── Valid book pages ─────────────────────────────────────────────────────

    /// [AI-generated]
    /// OL468431W is "The Great Gatsby" — a stable, well-known Works record.
    /// Verifies the page loads and displays a non-empty title.
    [Test]
    public async Task KnownWorksPage_LoadsAndDisplaysTitle()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL468431W");

        var title = await bookPage.GetTitleTextAsync();
        Assert.That(title, Is.Not.Empty);
        StringAssert.Contains("liao bu qi de gai ci bi", title.ToLower());
    }

    /// [AI-generated]
    /// At least one author link must be present — missing author links would
    /// break the book → author navigation flow.
    [Test]
    public async Task BookDetailPage_ShowsAtLeastOneAuthorLink()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL468431W");

        var count = await bookPage.GetAuthorCountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    /// [AI-generated]
    /// Subject links let users discover related books — they must be present
    /// on a well-catalogued work like Gatsby.
    [Test]
    public async Task WellCataloguedBook_HasSubjectLinks()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL468431W");

        var count = await bookPage.GetSubjectCountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    /// [AI-generated]
    /// End-to-end journey: search → click result card → land on a detail page.
    /// Tests the full user flow rather than jumping straight to a URL.
    [Test]
    public async Task NavigatingFromSearchResult_LandsOnBookDetailPage()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("Brave New World Huxley");

        var newUrl = await searchPage.ClickFirstResultAsync();
        Assert.That(newUrl, Does.Match(@"/(works|books)/"));

        var title = await Page.TitleAsync();
        StringAssert.Contains("open library", title.ToLower());
    }

    // ── Edition pages ────────────────────────────────────────────────────────

    /// [AI-generated]
    /// Tests the /books/ Edition URL scheme, which is separate from
    /// /works/. Both must load successfully.
    [Test]
    public async Task KnownEditionPage_LoadsCorrectly()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToEditionAsync("OL7353617M"); // A specific Gatsby edition

        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Couldn't find");
        var title = await Page.TitleAsync();
        Assert.That(title, Is.Not.Empty);
    }

    // ── Error handling ───────────────────────────────────────────────────────

    /// [AI-generated, modified]
    /// AI assumed the page would show a specific CSS class for 404s. In
    /// practice OpenLibrary may redirect or show a custom message. Modified
    /// to intercept the HTTP response status instead.
    [Test]
    public async Task NonExistentWorksId_ReturnsAppropriateErrorResponse()
    {
        var response = await Page.GotoAsync(
            "https://openlibrary.org/works/OL99999999999W");

        Assert.That(response?.Status, Is.Not.EqualTo(500));
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Traceback");
    }

    /// [AI-generated]
    /// A completely fabricated edition ID should not cause a server error.
    [Test]
    public async Task NonExistentEditionId_NoServerError()
    {
        var response = await Page.GotoAsync(
            "https://openlibrary.org/books/OL00000000M");

        Assert.That(response?.Status, Is.Not.EqualTo(500));
    }

    // ── Student-written placeholders ─────────────────────────────────────────

    /// [Student-written]
    /// HOW TO FIND: Search for an obscure or very old book; look for cards
    /// with no cover thumbnail in search results — those books often have
    /// incomplete catalogue entries. Note the OLID from the URL.
    /// WHAT TO TEST: The page renders without JS errors, shows the title,
    /// and displays a placeholder or gracefully omits the cover section.
    [Test]
    public async Task BookWithNoCoverImage_RendersWithoutLayoutBreakage()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL39650051W");

        // Title is present in the DOM even if visually hidden by CSS
        await Expect(bookPage.BookTitle).ToBeAttachedAsync();
        var title = await bookPage.GetTitleTextAsync();
        Assert.That(title, Is.Not.Empty);

        // No cover image is rendered — the page handles the missing cover gracefully
        var coverCount = await Page.Locator(
            "img[src*='covers.openlibrary.org']").CountAsync();
        Assert.That(coverCount, Is.EqualTo(0),
            "A book with no cover should not render a cover image");

        // Page must not show any error state
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Traceback");
    }

    /// [Student-written]
    /// HOW TO FIND: Search for books in non-English scripts or with unusual
    /// Unicode characters in their titles.
}
