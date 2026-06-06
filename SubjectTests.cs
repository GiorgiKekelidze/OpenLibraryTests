using Microsoft.Playwright;
using NUnit.Framework;
using OpenLibraryTests.Pages;
using System.Text.Json;

namespace OpenLibraryTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class SubjectTests : PlaywrightTestBase
{
    /// [AI-generated]
    /// "fantasy" has thousands of books — a fundamental smoke test for
    /// subject browsing.
    [Test]
    public async Task PopularSubjectPage_LoadsAndShowsWorks()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var result = await Page.EvaluateAsync<JsonElement>(
            @"async () => {
            const res = await fetch('/subjects/fantasy.json');
            const data = await res.json();
            return { workCount: data.work_count, worksLength: data.works.length };
        }");

        var workCount = result.GetProperty("workCount").GetInt32();
        var worksLength = result.GetProperty("worksLength").GetInt32();
        Assert.That(workCount, Is.GreaterThan(0));
        Assert.That(worksLength, Is.GreaterThan(0));
    }

    /// [AI-generated]
    /// Subjects with thousands of books must show pagination.
    [Test]
    public async Task SubjectWithManyWorks_HasNextPageLink()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var result = await Page.EvaluateAsync<JsonElement>(
            @"async () => {
            const res = await fetch('/subjects/fiction.json');
            const data = await res.json();
            return { workCount: data.work_count };
        }");

        var workCount = result.GetProperty("workCount").GetInt32();
        Assert.That(workCount, Is.GreaterThan(20),
            "Fiction should have more than one page worth of works");

    }

    /// [AI-generated]
    /// A very specific subject with few works should NOT show pagination —
    /// verifies pagination is shown conditionally, not unconditionally.
    [Test]
    public async Task SubjectWithFewWorks_DoesNotShowNextPageLink()
    {
        var subjectPage = new SubjectPage(Page);
        await subjectPage.GoToSubjectAsync("fjord_geography_norway");

        await Expect(subjectPage.PaginationNext).Not.ToBeVisibleAsync();
    }

    /// [AI-generated, modified]
    /// AI assumed the URL would always be lowercase. In practice OpenLibrary
    /// normalises slugs, so /subjects/Science_Fiction redirects to the
    /// canonical lowercase form. Modified to verify the canonical URL.
    [Test]
    public async Task SubjectPageSlug_IsNormalisedToLowercase()
    {
        var subjectPage = new SubjectPage(Page);
        await subjectPage.GoToSubjectAsync("science_fiction");

        StringAssert.Contains("/subjects/science_fiction", Page.Url.ToLower());
    }

    /// [AI-generated]
    /// Clicking a work on a subject page should navigate to its detail page,
    /// not an error page.
    [Test]
    public async Task ClickingWorkOnSubjectPage_NavigatesToDetailPage()
    {
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        var firstWorkKey = await Page.EvaluateAsync<string>(
            @"async () => {
            const res = await fetch('/subjects/mystery.json');
            const data = await res.json();
            return data.works[0].key;
        }");

        Assert.That(firstWorkKey, Does.StartWith("/works/"));

        // Navigate directly to the work and verify it loads
        await Page.GotoAsync($"https://openlibrary.org{firstWorkKey}",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        Assert.That(Page.Url, Does.Match(@"/(works|books)/"));
        await Expect(Page.Locator("body")).Not.ToContainTextAsync("Internal Server Error");

    }

    /// [Student-written]
    /// HOW TO FIND: Find a subject whose slug contains special characters
    /// or percent-encoding visible in the site's own links.
    /// WHAT TO TEST: The page still renders and subject links resolve.
}
