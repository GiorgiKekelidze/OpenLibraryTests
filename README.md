# OpenLibrary Test Suite (C# / Playwright / NUnit)

Automated test suite for [openlibrary.org](https://openlibrary.org).

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PowerShell (Windows) or bash (macOS / Linux)

## Setup & run

```bash
# 1. Restore NuGet packages
dotnet restore

# 2. Build
dotnet build

# 3. Install Playwright browsers (run once)
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
# on macOS/Linux if you don't have pwsh:
# dotnet tool install -g Microsoft.Playwright.CLI
# playwright install chromium

# 4. Run all tests
dotnet test

# 5. Run a single test class
dotnet test --filter "ClassName=SearchTests"

# 6. Run with verbose output
dotnet test --logger "console;verbosity=detailed"
```

## Project structure

```
├── Pages/
│   ├── BasePage.cs          # Shared navigation helpers
│   ├── SearchPage.cs        # Search bar, results list, pagination
│   ├── BookDetailPage.cs    # Book/Works/Edition detail pages
│   ├── AuthorPage.cs        # Author profile pages
│   └── SubjectPage.cs       # Subject browsing pages
│
├── Tests/
│   ├── SearchTests.cs       # Search functionality (AI-generated)
│   ├── BookDetailTests.cs   # Book detail pages  (AI-generated + scaffolds)
│   ├── AuthorTests.cs       # Author pages       (AI-generated + scaffolds)
│   ├── SubjectTests.cs      # Subject browsing   (AI-generated + scaffolds)
│   ├── ApiTests.cs          # REST API endpoints (AI-generated)
│   └── StudentWrittenTests.cs  # 4 self-written tests (fill these in)
│
├── PlaywrightTestBase.cs    # Base class: BrowserNewContextOptions, polite delay
├── OpenLibraryTests.csproj  # Project / package references
├── README.md
└── EXPLANATION.md           # Written explanation document (fill this in)
```

## Test annotations

Every test method has one of these annotations in its XML doc comment:

| Annotation | Meaning |
|---|---|
| `[AI-generated]` | Produced by AI, verified to pass without changes |
| `[AI-generated, modified]` | Produced by AI, then corrected or adjusted by student |
| `[Student-written]` | Written without AI assistance |

## Notes on the live site

OpenLibrary is a real production system, not a sandbox. This suite:

- Makes only **read-only GET requests** — no login, no state changes
- Uses a polite user-agent string identifying itself as a test suite
- Waits 700 ms between tests (`PlaywrightTestBase.PolitenessDelay`)
- Uses `[Ignore]` on student-written placeholders so the suite runs clean before they are filled in

Some tests may fail occasionally due to catalogue changes or server
slowness — that is expected with a live site and should be noted in your
test run report.
