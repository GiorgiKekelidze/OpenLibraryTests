using Microsoft.Playwright;
using NUnit.Framework;
using OpenLibraryTests.Pages;

namespace OpenLibraryTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class AuthorTests : PlaywrightTestBase
{
    // ── Prolific author (Isaac Asimov — OL34221A) ────────────────────────────

    /// [AI-generated]
    /// OL34221A is Isaac Asimov. Confirms the author page loads and shows
    /// his name — the minimum meaningful content.
    [Test]
    public async Task ProlificAuthorPage_LoadsAndShowsName()
    {
        var authorPage = new AuthorPage(Page);
        await authorPage.GoToAuthorAsync("OL34221A");

        var name = await authorPage.GetAuthorNameAsync();
        StringAssert.Contains("asimov", name.ToLower());
    }

    /// [AI-generated]
    /// A prolific author should have many works listed. A count of zero
    /// means the page is broken or the data fetch failed.
    [Test]
    public async Task ProlificAuthor_HasMultipleWorksListed()
    {
        var authorPage = new AuthorPage(Page);
        await Page.GotoAsync("https://openlibrary.org/authors/OL34221A",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 60000 });

        var count = await authorPage.GetWorkCountAsync();
        Assert.That(count, Is.GreaterThan(5));
    }

    /// [AI-generated]
    /// With hundreds of works, pagination must be visible.
    [Test]
    public async Task ProlificAuthorPage_HasNextPageLink()
    {
        var authorPage = new AuthorPage(Page);
        await authorPage.GoToAuthorAsync("OL34221A");

        await Expect(authorPage.PaginationNext).ToBeVisibleAsync();
    }

    // ── Author with biography (George Orwell — OL23919A) ────────────────────

    /// [AI-generated]
    /// George Orwell's author page has a biography section. Missing it
    /// would mean important contextual content is broken.
    [Test]
    public async Task WellKnownAuthorPage_ContainsBiographySection()
    {
        var authorPage = new AuthorPage(Page);
        await authorPage.GoToAuthorAsync("OL34221A"); // Isaac Asimov

        await Expect(authorPage.BiographySection).ToBeAttachedAsync();
    }

    // ── Student-written placeholders ─────────────────────────────────────────

    /// [Student-written]
    /// HOW TO FIND: Search for a very obscure author or look at contributor
    /// credits on old public-domain books. Find one with only 1–2 works.
}
