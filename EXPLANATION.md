# Written Explanation Document
## OpenLibrary Playwright Test Suite — C# / NUnit

---

## 1. Test Strategy

The OpenLibrary test suite validates core user-facing functionality and public APIs across a live production website.
We systematically test search workflows with various input types (known books, authors, special characters, empty queries, and long strings), 
ensuring the site handles edge cases gracefully. Pagination is verified across search results, author listings,
and subject pages to prevent duplicate or missing results. Book detail pages are tested against 
both Works (`/works/`) and Edition (`/books/`) URL patterns, confirming metadata displays correctly and links to
authors and subjects function as expected. Author profile pages are tested for prolific authors with extensive work 
lists and sparser profiles, validating pagination and biography sections. Subject browsing is verified for both popular 
and rare subjects, ensuring consistent navigation and accurate categorization. 
The public REST API is tested across `/api/books`, `/search.json`, `/works/*.json`, and `/authors/*.json` endpoints, 
confirming proper data structure and handling of valid/invalid inputs. Error handling is validated for non-existent IDs and edge-case queries. 
The suite prioritizes catching regressions in core search and discovery workflows, missing metadata rendering, pagination defects,
and API service errors, while avoiding authenticated features, admin interfaces, mobile layouts, and performance testing on the live production site.


---

## 2. Per-Test Explanations

**`SearchForKnownTitle_ReturnsResults`** [AI-generated]
This test verifies that searching for a well-known book title (e.g., "The Great Gatsby") returns at least one result, confirming the search index is functioning and basic keyword matching is working. It is important because it establishes a smoke test baseline—if a famous book cannot be found, the entire search system is broken.

**`SearchForKnownAuthor_ReturnsResults`** [AI-generated]
This test searches for a known author (e.g., "Isaac Asimov") and validates that at least one result appears, ensuring author-based search queries are indexed and matched correctly. This matters because users frequently search by author name rather than title.

**`SearchResultsUrl_ContainsQueryString`** [AI-generated]
This test verifies that after performing a search, the browser URL contains the search query as a parameter (e.g., `?query=gatsby`), confirming the site properly encodes search queries in the URL for bookmarking and sharing. It catches regressions where search state might be lost on page reload.

**`ClickingFirstResult_NavigatesToValidBookPage`** [AI-generated]
This test performs a search, clicks the first result, and validates that the page loads with book detail content (title, author, ISBN, etc.), ensuring the search-to-detail navigation workflow is not broken. It is a critical path test for user discovery.

**`EmptySearch_DoesNotCrashPage`** [AI-generated]
This test submits an empty search query and verifies the page does not crash or throw a server error, instead showing a graceful response (e.g., a message or the search page refreshed). It prevents a common edge case where missing input validation causes 500 errors.

**`SpecialCharacterSearch_NoServerError`** [AI-generated, modified]
This test searches with special characters (e.g., "Orwell's 1984" or "C++" or "Café") and validates a 200 status code is returned without server errors. The AI initially assumed the site would parse all characters cleanly, but the actual test needed to only assert success status rather than validate search results, because OpenLibrary's search occasionally returns empty results for special-character queries despite not crashing.

**`VeryLongQuery_IsHandledGracefully`** [AI-generated]
This test submits an extremely long search string (e.g., 500+ characters) and verifies the server does not return a 5xx error or timeout, confirming input validation and SQL/search engine query limits are properly enforced. It protects against denial-of-service vulnerabilities.

**`NumericQuery_ReturnsResults`** [AI-generated]
This test searches for numeric input (e.g., an ISBN or publication year) and validates that results are returned or a graceful empty-results message is shown, ensuring the search engine does not break on numeric-only queries.

**`BroadSearch_ShowsPaginationNextLink`** [AI-generated]
This test performs a broad search that typically returns many results (e.g., "book" or "the") and validates that a "Next" or pagination button is visible and clickable, confirming pagination UI is rendered when there are multiple result pages.

**`ClickingNextPage_UpdatesPageNumberInUrl`** [AI-generated, modified]
This test clicks the "Next" pagination button and validates that the URL parameter changes to reflect the new page (e.g., from `?page=1` to `?page=2`). The modification involved fixing the pagination selector—the AI initially generated a CSS selector that referenced a non-existent class name (`ChoosePage__btn--next`). The corrected test uses the actual DOM structure and validates the URL change to confirm pagination state is preserved.

**`Page2Results_AreDifferentFromPage1`** [AI-generated]
This test performs a broad search, captures the titles from page 1, navigates to page 2, and validates that the result set is different (no duplicates or exact repeats), confirming the pagination logic returns distinct records and does not loop back to page 1.

## 3 AI Reflection
Things the AI got wrong:

- Wrong OLIDs for Gatsby, Asimov, and Orwell — the AI invented IDs without being able to verify them against the live site
- `personal_name` vs `name` field in the Authors API — AI assumed the field name without actually checking the API response schema
- Fuzzy ISBN matching — AI assumed an invalid ISBN returns `{}` but OpenLibrary matched it to a real book instead
- Pagination selectors — AI used `ChoosePage__btn--next` which doesn't exist on the live site; the actual selector required DOM inspection
- Shadow DOM — AI generated CSS selectors for pagination and subject pages that return 0 in the browser Console because they're inside Lit web components (Shadow DOM elements not accessible via standard CSS selectors)
- Bot detection — AI never anticipated that rapid programmatic navigation triggers a CAPTCHA, slowing down test runs on the live site
- `[itemprop='author'] a` vs `a[itemprop='author']` — the attribute was on the `<a>` itself, not a parent element
- Orwell has no biography in the DOM despite being a famous author — the AI assumed all prolific authors would have biography sections

Things the AI did well:

- Page Object Model structure was solid and needed minimal changes
- API tests were mostly correct in structure and endpoint paths
- Edge case suggestions (empty query, special characters, long strings) were good starting points and mostly validated


## 4. Prompt Log


https://claude.ai/share/55f0594c-6970-424b-94d4-437c8d43708b

---
