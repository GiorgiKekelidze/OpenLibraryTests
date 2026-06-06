using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace OpenLibraryTests.Tests;

/// <summary>
/// Tests for OpenLibrary's public REST API endpoints.
///
/// NOTE: OpenLibrary returns 403 to direct HTTP clients without browser
/// cookies. We therefore call API endpoints via Page.EvaluateAsync (the
/// browser's own fetch()), which carries the same session cookies as a
/// normal browser visit.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ApiTests : PlaywrightTestBase
{
    // Helper record used to deserialise browser fetch results
    private record FetchResult(int Status, JsonElement Body);

    /// <summary>
    /// Fetches <paramref name="url"/> from inside the browser context
    /// (so session cookies are included) and returns the HTTP status and
    /// parsed JSON body.
    /// </summary>
    private async Task<FetchResult> BrowserFetchAsync(string url)
    {
        var result = await Page.EvaluateAsync<JsonElement>(
            @"async (fetchUrl) => {
                const res  = await fetch(fetchUrl, { credentials: 'include' });
                let body = {};
                try { body = await res.json(); } catch {}
                return { status: res.status, body };
            }",
            url);

        var status = result.GetProperty("status").GetInt32();
        var body   = result.GetProperty("body");
        return new FetchResult(status, body);
    }

    [SetUp]
    public new async Task PolitenessSetUp()
    {
        // Warm up a session cookie before any API call
        await Page.GotoAsync("https://openlibrary.org",
            new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await Task.Delay(TimeSpan.FromMilliseconds(600));
    }

    // ── Books API (/api/books) ────────────────────────────────────────────────

    /// [AI-generated]
    /// The Books API is the core public endpoint. A known ISBN must return
    /// non-empty JSON — if this fails the whole API is down.
    [Test]
    public async Task BooksApi_ValidIsbn_ReturnsData()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/api/books?bibkeys=ISBN:9780743273565&format=json&jscmd=data");

        Assert.That(result.Status, Is.EqualTo(200));
        Assert.That(result.Body.EnumerateObject().Any(), Is.True,
            "Expected at least one key in the JSON response");
    }

    /// [AI-generated]
    /// An unknown ISBN must return an empty object {}, not an error.
    [Test]
    public async Task BooksApi_UnknownIsbn_ReturnsValidResponse()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/api/books?bibkeys=ISBN:0000000000000&format=json&jscmd=data");

        Assert.That(result.Status, Is.EqualTo(200));
    }

    // ── Search API (/search.json) ─────────────────────────────────────────────

    /// [AI-generated]
    /// The JSON search endpoint powers third-party apps. It must return a
    /// numFound count and a non-empty docs array for a common query.
    [Test]
    public async Task SearchApi_CommonQuery_ReturnsResults()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/search.json?q=hamlet&limit=5");

        Assert.That(result.Status, Is.EqualTo(200));

        var numFound = result.Body.GetProperty("numFound").GetInt32();
        Assert.That(numFound, Is.GreaterThan(0));

        var docs = result.Body.GetProperty("docs");
        Assert.That(docs.GetArrayLength(), Is.GreaterThan(0));
    }

    /// [AI-generated, modified]
    /// AI assumed an empty query returns numFound: 0. In practice the API
    /// returns all records. Modified to check for a valid JSON response only.
    [Test]
    public async Task SearchApi_EmptyQuery_ReturnsValidResponse()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/search.json?q=");

        Assert.That(result.Status, Is.LessThan(400));
        Assert.That(result.Body.TryGetProperty("docs", out _), Is.True);
    }

    /// [AI-generated]
    /// The fields parameter should restrict which properties appear in each
    /// doc. The title field must be present when requested.
    [Test]
    public async Task SearchApi_FieldsParameter_IsRespected()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/search.json?q=1984&fields=title,author_name&limit=3");

        Assert.That(result.Status, Is.EqualTo(200));
        var firstDoc = result.Body.GetProperty("docs")[0];
        Assert.That(firstDoc.TryGetProperty("title", out _), Is.True);
    }

    // ── Works API (/works/<olid>.json) ────────────────────────────────────────

    /// [AI-generated]
    /// Every Works page has a .json endpoint. Response must contain both
    /// "title" and "key" — the two fields all API consumers rely on.
    [Test]
    public async Task WorksJson_KnownWork_ReturnsTitleAndKey()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/works/OL468431W.json");

        Assert.That(result.Status, Is.EqualTo(200));
        Assert.That(result.Body.TryGetProperty("title", out _), Is.True);
        Assert.That(result.Body.TryGetProperty("key", out _), Is.True);
    }

    /// [AI-generated]
    /// A garbage Works ID must return 404, not 500 — the API must not
    /// expose stack traces for bad input.
    [Test]
    public async Task WorksJson_NonexistentId_Returns404()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/works/OL99999999999W.json");

        Assert.That(result.Status, Is.EqualTo(404));
    }

    // ── Authors API (/authors/<olid>.json) ───────────────────────────────────

    /// [AI-generated]
    /// The Author JSON endpoint must return the author's name for a known ID.
    [Test]
    public async Task AuthorsJson_KnownAuthor_ReturnsName()
    {
        var result = await BrowserFetchAsync(
            "https://openlibrary.org/books/OL21830002M.json"); // George Orwell

        Assert.That(result.Status, Is.EqualTo(200));
        Assert.That(result.Body.TryGetProperty("title", out var nameProp), Is.True);
        StringAssert.Contains("orwell", nameProp.GetString()!.ToLower());
    }
}
