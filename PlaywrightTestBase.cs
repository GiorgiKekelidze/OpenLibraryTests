using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace OpenLibraryTests;

/// <summary>
/// Base class for all page-level tests.
/// Inherits Microsoft.Playwright.NUnit.PageTest which provides:
///   - a fresh <see cref="IPage"/> per test
///   - a <see cref="IBrowser"/> and <see cref="IBrowserContext"/>
///   - automatic cleanup
///
/// Override <see cref="ContextOptions"/> to set shared context defaults
/// (viewport, user-agent, base URL, etc.).
/// </summary>
public class PlaywrightTestBase : PageTest
{
    protected const string BaseUrl = "https://openlibrary.org";

    // Polite delay between tests so we don't hammer the live server
    protected static readonly TimeSpan PolitenessDelay = TimeSpan.FromMilliseconds(700);

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = BaseUrl,
            UserAgent = "Mozilla/5.0 (compatible; PlaywrightNUnit/1.0; student-project; non-destructive)",
            ViewportSize = new ViewportSize { Width = 1280, Height = 900 },
        };
    }

    [SetUp]
    public async Task PolitenessSetUp()
    {
        Page.SetDefaultTimeout(60000);
        await Task.Delay(PolitenessDelay);
    }
}
