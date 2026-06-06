using Microsoft.Playwright;
using NUnit.Framework;
using OpenLibraryTests.Pages;

namespace OpenLibraryTests.Tests;

/// <summary>
/// ════════════════════════════════════════════════════════════════════════════
/// IMPORTANT — READ BEFORE EDITING
/// ════════════════════════════════════════════════════════════════════════════
/// This file contains scaffolding for your 4 required self-written tests.
/// Every test uses [Ignore] so the suite runs cleanly before you fill them in.
///
/// Your job:
///   1. Spend at least 30 minutes exploring openlibrary.org manually.
///   2. Replace each TODO comment with real assertions and a real OLID/URL.
///   3. Remove the [Ignore] attribute once a test is complete.
///   4. Write your discovery story in EXPLANATION.md.
///
/// All tests in this file are [Student-written].
/// ════════════════════════════════════════════════════════════════════════════
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class StudentWrittenTests : PlaywrightTestBase
{
    // ── Self-written test 1: Books with incomplete data ──────────────────────

    /// [Student-written]
    /// HOW TO FIND:
    ///   1. Search for something obscure — an old pamphlet, a government
    ///      report, a book with very few editions.
    ///   2. Look for result cards with no cover thumbnail; those books often
    ///      have incomplete catalogue entries.
    ///   3. Open one and note the OLID in the URL (/works/OL_____W).
    ///   4. Observe: what sections are missing? Does the layout shift?
    ///      Is there a "no cover" placeholder?
    ///
    /// WHAT TO TEST:
    ///   - The &lt;h1&gt; title is visible and non-empty.
    ///   - The page does not show a JS error banner.
    ///   - A placeholder image or empty cover area is shown gracefully.

    // ── Self-written test 2: Search type filter ──────────────────────────────

    /// [Student-written]
    /// HOW TO FIND:
    ///   1. Go to openlibrary.org and perform any search.
    ///   2. Notice the dropdown next to the search bar: All / Title / Author
    ///      / Subject / Lists.
    ///   3. Switch it to "Author" and search for a name that also appears in
    ///      book titles, e.g. "Joyce".
    ///   4. Compare results vs. the same query in "All" mode.
    ///   5. Note the URL parameter: ?q=joyce&amp;type=author.
    ///
    /// WHAT TO TEST:
    ///   - URL contains type=author after changing the dropdown.
    ///   - Result count differs from "All" mode (filter has an effect).
    ///   - Result cards show author names, not book title cards.
    [Test]
    public async Task SearchTypeFilter_AuthorSearch_NavigatesToAuthorResultsPage()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        await Page.Locator(".search-bar select").SelectOptionAsync("author");
        await Page.Locator("input[name='q']").First.FillAsync("Joyce");
        await Page.Locator("input[name='q']").First.PressAsync("Enter");

        await Page.WaitForURLAsync("**/search/authors**",
            new() { Timeout = 60000 });

        StringAssert.Contains("/search/authors", Page.Url);
        StringAssert.Contains("Joyce", Page.Url);
    }


    [Test]
    public async Task AddToListButton_WhenLoggedOut_PromptsForLogin()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL39650051W");

        var addToListBtn = Page.Locator("button.js-login-intent[data-action='Want to Read']");
        await Expect(addToListBtn).ToBeVisibleAsync();

        await Task.WhenAll(
            Page.WaitForNavigationAsync(new() { WaitUntil = WaitUntilState.DOMContentLoaded }),
            addToListBtn.ClickAsync()
        );

        // Should redirect to login, not silently succeed
        StringAssert.Contains("account", Page.Url.ToLower());

        // Must not show a success/activated state
        await Expect(Page.Locator(".activated-check")).Not.ToBeVisibleAsync();
    }
    // ── Self-written test 3: "Want to Read" unauthenticated state ────────────

    /// [Student-written]
    /// HOW TO FIND:
    ///   1. Open any book detail page (e.g. /works/OL468431W).
    ///   2. Without logging in, locate the "Want to Read" / "Currently
    ///      Reading" / "Already Read" button cluster near the top.
    ///   3. Click it while NOT logged in.
    ///   4. Does a login modal appear? Does the page redirect to
    ///      /account/login? Or does it silently fail?
    ///
    /// WHAT TO TEST:
    ///   - The "Want to Read" button is visible on the page.
    ///   - Clicking it triggers a login prompt (modal or redirect).
    ///   - The button does NOT enter a "success" / "added" state.
    [Test]
    public async Task InvalidIsbnUrl_Returns404NotServerError()
    {
        var response = await Page.GotoAsync("https://openlibrary.org/isbn/0000000000");

        Assert.That(response?.Status, Is.EqualTo(404));
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Traceback");
    }


    // ── Self-written test 4: your own discovery ──────────────────────────────

    /// [Student-written]
    /// HOW TO FIND:
    ///   Explore the site until you find a behaviour that surprised you,
    ///   seemed inconsistent, or that none of the AI tests covered.
    ///
    ///   Examples of the kinds of things students have found in the past:
    ///     - The /isbn/&lt;isbn&gt; redirect doesn't always point to the right edition
    ///     - Some author pages show "birth date unknown" in different formats
    ///     - A subject slug that returns 0 results even though tagged books exist
    ///     - Searching with Unicode (Arabic, Chinese) works but URL-encodes differently
    ///     - The home page "Trending" section changes daily — what's testable about it?
    ///
    ///   Your finding does NOT need to be a bug. It can be any interesting,
    ///   non-obvious behaviour worth verifying automatically.
    ///
    /// WHAT TO TEST:
    ///   Write 2–3 sentences as a comment above the test body describing what
    ///   you found, then write the assertions.
    [Test]
    public async Task BookWithMissingCover_RendersWithoutLayoutBreakage()
    {
        var bookPage = new BookDetailPage(Page);
        await bookPage.GoToWorkAsync("OL39650051W");

        await Expect(bookPage.BookTitle).ToBeAttachedAsync();
        var title = await bookPage.GetTitleTextAsync();
        StringAssert.Contains("komble", title.ToLower());

        // No server error on the page
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");

        // Cover image should be absent — the page handles missing cover gracefully
        var coverCount = await Page.Locator(
            ".cover-wrapper img, .book-cover img, img[src*='covers']").CountAsync();
        Assert.That(coverCount, Is.EqualTo(0),
            "A book with no cover should not render a broken image");
    }
}
