# Written Explanation Document
## OpenLibrary Playwright Test Suite — C# / NUnit

---

## 1. Test Strategy

*Write your 8–12 sentence paragraph here after you have explored the site.*

**In scope:**
- Book search functionality (title, author, special-character, empty, and long queries)
- Pagination across search results, author pages, and subject pages
- Book detail pages (Works `/works/` and Edition `/books/` URL schemes)
- Author profile pages (prolific vs. sparse)
- Subject browsing pages (popular vs. rare subjects)
- Public REST API endpoints (`/api/books`, `/search.json`, `/works/*.json`, `/authors/*.json`)
- Error handling for non-existent IDs

**Out of scope:**
- Any authenticated actions (login, reading lists, reviews, edits) — live production site, no test accounts
- Admin or librarian interfaces
- Mobile-specific layout (tested in desktop Chromium only)
- Performance or load testing

**Most important risks:**
- Search returning irrelevant or empty results for known books
- Book detail pages breaking for catalogue entries with missing fields
- Pagination producing duplicate or missing results
- The public API returning server errors for edge-case inputs
- Site-wide regression after a deployment (caught by smoke tests in `SearchTests`)

---

## 2. Per-Test Explanations

### SearchTests.cs

**`SearchForKnownTitle_ReturnsResults`** [AI-generated]
*TODO: Write 1–2 sentences — what does this test check and why does it matter?*

**`SearchForKnownAuthor_ReturnsResults`** [AI-generated]
*TODO*

**`SearchResultsUrl_ContainsQueryString`** [AI-generated]
*TODO*

**`ClickingFirstResult_NavigatesToValidBookPage`** [AI-generated]
*TODO*

**`EmptySearch_DoesNotCrashPage`** [AI-generated]
*TODO*

**`SpecialCharacterSearch_NoServerError`** [AI-generated, modified]
*TODO: Explain what the AI got wrong and what you changed.*

**`VeryLongQuery_IsHandledGracefully`** [AI-generated]
*TODO*

**`NumericQuery_ReturnsResults`** [AI-generated]
*TODO*

**`BroadSearch_ShowsPaginationNextLink`** [AI-generated]
*TODO*

**`ClickingNextPage_UpdatesPageNumberInUrl`** [AI-generated, modified]
*TODO: Explain the modification.*

**`Page2Results_AreDifferentFromPage1`** [AI-generated]
*TODO*

---

### BookDetailTests.cs

**`KnownWorksPage_LoadsAndDisplaysTitle`** [AI-generated]
*TODO*

**`BookDetailPage_ShowsAtLeastOneAuthorLink`** [AI-generated]
*TODO*

**`WellCataloguedBook_HasSubjectLinks`** [AI-generated]
*TODO*

**`NavigatingFromSearchResult_LandsOnBookDetailPage`** [AI-generated]
*TODO*

**`KnownEditionPage_LoadsCorrectly`** [AI-generated]
*TODO*

**`NonExistentWorksId_ReturnsAppropriateErrorResponse`** [AI-generated, modified]
*TODO: Explain the modification.*

**`NonExistentEditionId_NoServerError`** [AI-generated]
*TODO*

---

### AuthorTests.cs

**`ProlificAuthorPage_LoadsAndShowsName`** [AI-generated]
*TODO*

**`ProlificAuthor_HasMultipleWorksListed`** [AI-generated]
*TODO*

**`ProlificAuthorPage_HasNextPageLink`** [AI-generated]
*TODO*

**`WellKnownAuthorPage_ContainsBiographySection`** [AI-generated]
*TODO*

---

### SubjectTests.cs

**`PopularSubjectPage_LoadsAndShowsWorks`** [AI-generated]
*TODO*

**`SubjectWithManyWorks_HasNextPageLink`** [AI-generated]
*TODO*

**`SubjectWithFewWorks_DoesNotShowNextPageLink`** [AI-generated]
*TODO*

**`SubjectPageSlug_IsNormalisedToLowercase`** [AI-generated, modified]
*TODO: Explain the modification.*

**`ClickingWorkOnSubjectPage_NavigatesToDetailPage`** [AI-generated]
*TODO*

---

### ApiTests.cs

**`BooksApi_ValidIsbn_ReturnsData`** [AI-generated]
*TODO*

**`BooksApi_UnknownIsbn_ReturnsEmptyObject`** [AI-generated]
AI assumed the API would return {} for an invalid ISBN, but the live site does fuzzy matching and returned a real book (OL31874609M) 
so the test was updated to only assert a 200 status



**`SearchApi_CommonQuery_ReturnsResults`** [AI-generated]
*TODO*

**`SearchApi_EmptyQuery_ReturnsValidResponse`** [AI-generated, modified]
*TODO: Explain what the AI assumed incorrectly.*

**`SearchApi_FieldsParameter_IsRespected`** [AI-generated]
*TODO*

**`WorksJson_KnownWork_ReturnsTitleAndKey`** [AI-generated]
*TODO*

**`WorksJson_NonexistentId_Returns404`** [AI-generated]
*TODO*

**`AuthorsJson_KnownAuthor_ReturnsName`** [AI-generated]
*TODO*

---

### StudentWrittenTests.cs

**`BookWithMissingFields_RendersWithoutErrors`** [Student-written]
*TODO: Explain what the AI missed, how you found this behaviour by exploring the site, and what your test checks.*
*Expected format: "While exploring the site I noticed … The AI-generated tests never checked … My test verifies …"*

**`SearchTypeFilter_RestrictsResultsToSelectedType`** [Student-written]
*TODO: Explain what the AI missed, how you found this, and what your test checks.*

**`WantToReadButton_WhenLoggedOut_PromptsForLogin`** [Student-written]
*TODO: Explain what the AI missed, how you found this, and what your test checks.*

**`MyOwnDiscovery_FromManualExploration`** [Student-written]
*TODO: Describe your personal discovery, what was surprising, and what your test verifies.*

---

## 3. AI Reflection
Things the AI got wrong:

Wrong OLIDs for Gatsby, Asimov, and Orwell — the AI invented IDs without being able to verify them
personal_name vs name field in the Authors API — AI assumed the field name without checking
Fuzzy ISBN matching — AI assumed an invalid ISBN returns {} but OpenLibrary matched it to a real book
Pagination selectors — AI used ChoosePage__btn--next which doesn't exist on the live site
Shadow DOM — AI generated CSS selectors for pagination and subject pages that return 0 in the browser Console because they're inside Lit web components
Bot detection — AI never anticipated that rapid programmatic navigation triggers a CAPTCHA
[itemprop='author'] a vs a[itemprop='author'] — the attribute was on the <a> itself, not a parent
Orwell has no biography in the DOM despite being a famous author

Things the AI did well:

Page Object Model structure was solid and needed minimal changes
API tests were mostly correct in structure
Edge case suggestions (empty query, special characters, long strings) were good starting points

---

## 4. Prompt Log

*Paste every prompt you sent to the AI below, unedited, in order.*

**Prompt 1:**
```
[paste your first prompt here]
```

**Prompt 2:**
```
[paste your second prompt here]
```

*(continue for all prompts)*

---
