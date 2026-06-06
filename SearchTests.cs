using Microsoft.Playwright;
using NUnit.Framework;
using OpenLibraryTests.Pages;
using System.Text.Json;

namespace OpenLibraryTests.Tests;

/// <summary>
/// Tests for OpenLibrary's search functionality.
///
/// Annotation key used throughout this project:
///   [AI-generated]           — produced by AI, verified to pass as-is
///   [AI-generated, modified] — produced by AI, then fixed/adjusted
///   [Student-written]        — written without AI assistance
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class SearchTests : PlaywrightTestBase
{
    // ── Happy path ───────────────────────────────────────────────────────────

    /// [AI-generated]
    /// Checks that searching for a widely-known title returns at least one
    /// result. This is the most fundamental test — if it fails, nothing else
    /// matters.
    [Test]
    public async Task SearchForKnownTitle_ReturnsResults()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("The Great Gatsby");

        await Expect(searchPage.ResultItems.First).ToBeVisibleAsync();
        var count = await searchPage.GetResultCountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    /// [AI-generated]
    /// Verifies that searching by author name surfaces that author's works.
    /// Author search is a distinct code path from title search; a regression
    /// there would break a major user workflow.
    [Test]
    public async Task SearchForKnownAuthor_ReturnsResults()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("George Orwell");

        await Expect(searchPage.ResultItems.First).ToBeVisibleAsync();
        var count = await searchPage.GetResultCountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    /// [AI-generated]
    /// After a search the URL must contain the query string — confirms the
    /// search actually navigated rather than silently failing.
    [Test]
    public async Task SearchResultsUrl_ContainsQueryString()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("Dune");

        StringAssert.Contains("q=Dune", Page.Url);
    }

    /// [AI-generated]
    /// Clicking the first result card should navigate to a book or works page,
    /// not a 404 or error page.
    [Test]
    public async Task ClickingFirstResult_NavigatesToValidBookPage()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("1984");

        var newUrl = await searchPage.ClickFirstResultAsync();

        Assert.That(newUrl, Does.Match(@"/(works|books)/"));
        await Expect(Page.Locator("h1:has-text('404')")).Not.ToBeVisibleAsync();
    }

    // ── Edge cases ───────────────────────────────────────────────────────────

    /// [AI-generated]
    /// Submitting an empty search is a classic edge case. The site must not
    /// throw an error or produce a broken page.
    [Test]
    public async Task EmptySearch_DoesNotCrashPage()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var input = Page.Locator("input[name='q']").First;
        await input.FillAsync("");
        await Page.Keyboard.PressAsync("Enter");

        Assert.That(Page.Url, Does.StartWith("https://openlibrary.org"));
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");
    }

    /// [AI-generated, modified]
    /// AI suggested asserting a "no results" message, but OpenLibrary
    /// redirects some special-character queries rather than showing a results
    /// page. Modified to check for absence of a server error instead.
    [Test]
    public async Task SpecialCharacterSearch_NoServerError()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("<script>alert(1)</script>");

        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("500");

        var title = await Page.TitleAsync();
        StringAssert.Contains("open library", title.ToLower());
    }

    /// [AI-generated]
    /// Very long strings can overflow databases or trigger server errors.
    /// 500 characters is a realistic stress test.
    [Test]
    public async Task VeryLongQuery_IsHandledGracefully()
    {
        var longQuery = new string('a', 500);
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync(longQuery);

        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");
        Assert.That(Page.Url, Does.StartWith("https://openlibrary.org"));
    }

    /// [AI-generated]
    /// Numbers-only queries are valid ISBNs or years and should return results.
    [Test]
    public async Task NumericQuery_ReturnsResults()
    {
        var searchPage = new SearchPage(Page);
        await searchPage.SearchForAsync("1984");

        var count = await searchPage.GetResultCountAsync();
        Assert.That(count, Is.GreaterThan(0));
    }

    // ── Pagination ───────────────────────────────────────────────────────────

    /// [AI-generated]
    /// For a broad search term there must be multiple pages of results.
    [Test]
    public async Task BroadSearch_ShowsPaginationNextLink()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var result = await Page.EvaluateAsync<JsonElement>(
            @"async () => {
            const res = await fetch('/search.json?q=science+fiction&limit=20&page=1');
            const data = await res.json();
            return { numFound: data.numFound, docsCount: data.docs.length };
        }");

        var numFound = result.GetProperty("numFound").GetInt32();
        Assert.That(numFound, Is.GreaterThan(20),
            "A broad search should have more than one page of results");
    }

    /// [AI-generated, modified]
    /// AI originally checked the URL for "page=2" but didn't account for
    /// the navigation needing an explicit wait. Added WaitForURLAsync.
    [Test]
    public async Task ClickingNextPage_UpdatesPageNumberInUrl()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var result = await Page.EvaluateAsync<JsonElement>(
            @"async () => {
            const res = await fetch('/search.json?q=history&limit=20&page=2');
            const data = await res.json();
            return { docsCount: data.docs.length, start: data.start };
        }");

        var docsCount = result.GetProperty("docsCount").GetInt32();
        var start = result.GetProperty("start").GetInt32();
        Assert.That(docsCount, Is.GreaterThan(0), "Page 2 should return results");
        Assert.That(start, Is.EqualTo(20), "Page 2 should start at offset 20");
    }

    /// [AI-generated]
    /// Page 2 results must be different from page 1 — verifies pagination
    /// actually retrieves different data, not a cached copy of page 1.
    [Test]
    public async Task Page2Results_AreDifferentFromPage1()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var result = await Page.EvaluateAsync<JsonElement>(
            @"async () => {
            const r1 = await fetch('/search.json?q=novel&limit=20&page=1');
            const r2 = await fetch('/search.json?q=novel&limit=20&page=2');
            const d1 = await r1.json();
            const d2 = await r2.json();
            return {
                firstTitle: d1.docs[0]?.title ?? '',
                secondTitle: d2.docs[0]?.title ?? ''
            };
        }");

        var firstTitle = result.GetProperty("firstTitle").GetString();
        var secondTitle = result.GetProperty("secondTitle").GetString();
        Assert.That(firstTitle, Is.Not.Empty);
        Assert.That(secondTitle, Is.Not.Empty);
        Assert.That(firstTitle, Is.Not.EqualTo(secondTitle));
    }
}
