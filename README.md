# Northumbria Healthcare website search

These acceptance tests check whether visitors can find healthcare services on the [Northumbria Healthcare NHS Foundation Trust website](https://www.northumbria.nhs.uk/).

## Test coverage

[HealthcareInformationSearch.feature](Features/Search/HealthcareInformationSearch.feature) defines **six test cases**. Each case opens the NHS website, checks the home page title and declines optional cookies.

| Scenario | Tags | Cases | What the test checks |
| --- | --- | ---: | --- |
| Find healthcare information by keyword | `@smoke`, `@criticalPath` | 3 | For `Cardiology`, `Diabetes` and `Pharmacy`, the search field retains the keyword, the results heading and list are visible, and neither no-results message is visible. |
| Search for a keyword with no matching results | `@regression` | 1 | Searching for `Cardology` (deliberate misspelling) displays both “No page results found.” and “No file results found.” |
| View suggestions after an empty search | `@regression` | 1 | Submitting an empty search displays the heading “You might also be interested in...” |
| Open a service page from the search results | `@regression` | 1 | Selecting the link named exactly “Cardiology” opens a page with a visible “Cardiology” heading. |

[SearchSteps](StepDefinitions/SearchSteps.cs) checks that every first-page result has a link and at least one visible linked result contains the keyword. Only the Cardiology scenario follows a link and checks the destination heading.

## Technology stack

The suite uses C# on .NET 10, Reqnroll for Gherkin scenarios, NUnit for test execution, Playwright for browser automation and Allure for reporting. The [project file](Northumbria.AcceptanceTests.csproj) lists package versions.

## Prerequisites

Install the .NET 10 SDK and PowerShell 7 (`pwsh`) on both Windows and macOS. PowerShell runs the Playwright browser installation script.

- **Windows** — Use PowerShell 7 for the commands below. The built-in Windows PowerShell 5.1 does not provide `pwsh`.
- **macOS** — Use Terminal with Zsh or Bash. Make sure `pwsh` is available in your shell.
- Network access to the NHS website
- Optional for HTML reports — an Allure CLI that supports `generate --single-file`. Check that `allure --version` works in your terminal.

## Project structure

| Path | Responsibility |
| --- | --- |
| [Northumbria.AcceptanceTests.slnx](Northumbria.AcceptanceTests.slnx) | Solution containing the [test project](Northumbria.AcceptanceTests.csproj) |
| [Features/Search/](Features/Search/) | Gherkin scenarios, shared background and keyword examples |
| [StepDefinitions/](StepDefinitions/) | Common navigation steps, search actions and assertions |
| [Pages/](Pages/) | Home and search results page objects, plus [Services/CardiologyPage.cs](Pages/Services/CardiologyPage.cs) |
| [Configuration/](Configuration/) | Settings models and validation for [appsettings.json](appsettings.json) and overrides |
| [Drivers/PlaywrightDriver.cs](Drivers/PlaywrightDriver.cs) | Shared browser, isolated contexts, traces and video |
| [Hooks/TestHooks.cs](Hooks/TestHooks.cs) | Run and scenario setup, failure screenshots and teardown |
| [TestData/](TestData/) | [TestDataLoader](TestData/TestDataLoader.cs) and embedded JSON for the expected home page title |
| [Reporting/AllureManager.cs](Reporting/AllureManager.cs) | Allure environment details, attachments and HTML generation |
| [pipeline.yml](pipeline.yml) | Azure Pipelines smoke tests and artifact publishing |
| `TestReports/` | Generated HTML report and optional Playwright evidence |

## Local setup

### 1. Open the test project

Run all commands from the repository root, which contains [Northumbria.AcceptanceTests.csproj](Northumbria.AcceptanceTests.csproj).

### 2. Configure the website and browser

The shared [appsettings.json](appsettings.json) opens Chromium in headed mode at 1920 × 1080. For optional local overrides, create `appsettings.local.json` beside the project file. If it already exists, update the values you need. Keep this file out of version control.

```json
{
  "AppSettings": {
    "BrowserConfig": {
      "Headless": true,
      "ViewportWidth": 1440,
      "ViewportHeight": 900
    },
    "ReportingConfig": {
      "OpenReport": false,
      "CaptureTraceOnFailure": true,
      "CaptureVideoOnFailure": true
    }
  }
}
```

This example runs headlessly, keeps traces and videos for failed cases and leaves the HTML report closed. Omitted keys inherit their shared defaults.

### 3. Build and install Chromium

**Windows (PowerShell 7)**

```powershell
dotnet build
pwsh .\bin\Debug\net10.0\playwright.ps1 install chromium
```

**macOS (Zsh or Bash)**

```sh
dotnet build
pwsh ./bin/Debug/net10.0/playwright.ps1 install chromium
```

The build restores packages, copies the settings files and creates the Playwright installation script. For Firefox or WebKit, replace `chromium` in both the settings and the install command with `firefox` or `webkit`. Run the suite once per browser.

## Run from the terminal

On Windows and macOS, run all six cases from the repository root.

```sh
dotnet test
```

To list the cases or run a subset, choose one of these commands.

```sh
# List the six cases without launching a browser
dotnet test --list-tests

# Run the three search examples (also tagged criticalPath)
dotnet test --filter "TestCategory=smoke"
dotnet test --filter "TestCategory=criticalPath"

# Run the three regression scenarios
dotnet test --filter "TestCategory=regression"

# Run only the navigation scenario
dotnet test --filter "FullyQualifiedName~OpenAServicePageFromTheSearchResults"
```

## Run from the IDE

Complete the browser installation and configuration above, open the project and build it. Rebuild after changing a feature file so the generated tests reflect the new scenarios.

- **Visual Studio** — Open **Test → Test Explorer**. Expand the test project, select a scenario or example row and choose **Run** or **Debug**. Use **Run All** for the suite.
- **JetBrains Rider** — Open **View → Tool Windows → Unit Tests**. Expand the project and select a test or the project node. Choose **Run** or **Debug**.

The search outline appears as three parameterized cases. Look for `FindHealthcareInformationByKeyword` and expand it to select a single term. If discovery is empty, check the build output and compare with `dotnet test --list-tests`.

## Reports and failure evidence

With the shared settings, the runner uses the Allure CLI to generate and open a single-file HTML report. Set `ReportingConfig.GenerateReport` to `false` to skip HTML generation or `OpenReport` to `false` to skip opening it.

| Output | Default location for a local Debug build | Enabled locally |
| --- | --- | --- |
| Raw Allure results | `bin/Debug/net10.0/allure-results/` | Yes |
| HTML report | `TestReports/allure-report/index.html` | Yes |
| Full-page screenshot and current URL | Allure attachments for failed steps | Yes |
| Playwright trace | `TestReports/playwright-evidence/Traces/*.zip` | No |
| Playwright video | `TestReports/playwright-evidence/Videos/*.webm` | No |

Relative paths in `ReportingConfig` resolve from the build output directory. When enabled, tracing and recording start during scenario setup. The driver saves traces for failures and deletes videos for passing cases.

## GitHub Actions

[Acceptance tests](.github/workflows/acceptance-tests.yml) runs the full suite in headless Chromium on Ubuntu on every branch and tag push. In GitHub, open **Actions → Acceptance tests**, select a run and download `acceptance-results` for the TRX results, Allure HTML report and any failure traces or videos.

## Azure Pipelines

On changes to `main`, [pipeline.yml](pipeline.yml) builds in Release mode on Ubuntu and runs the three `smoke` examples in headless Chromium. It enables failure screenshots, disables automatic report opening and writes test results to `TestResults/acceptance.trx`.

The pipeline parameters `generateReport`, `captureTraceOnFailure` and `captureVideoOnFailure` all default to `true`. The pipeline publishes the HTML file as `allure-report` and collects enabled traces and videos in `playwright-evidence`, even when tests fail.

## Framework architecture

[CommonSteps](StepDefinitions/CommonSteps.cs) opens the home page and checks its title against `Homepage.Title` in [testData.json](TestData/testData.json). The build embeds this file as `testData.json` in the test assembly. Rebuild after editing it. The hooks load it once per run and inject `TestDataLoader` into the steps. [HomePage](Pages/HomePage.cs) submits the search. [SearchResultsPage](Pages/SearchResultsPage.cs) waits for the search URL and DOM to load before the steps check the results or follow a link.

### Configuration

[TestHooks](Hooks/TestHooks.cs) calls [ConfigurationLoader](Configuration/ConfigurationLoader.cs) once per run to load and validate [AppSettings](Configuration/AppSettings.cs). Later sources override earlier values for the same key.

1. Required `appsettings.json` supplies shared defaults.
2. Optional `appsettings.local.json` supplies machine-specific values.
3. .NET user secrets apply when a user secrets ID is configured.
4. Environment variables take precedence.

`ApplicationConfig.BaseUrl` must be an absolute HTTP or HTTPS URL. `BrowserConfig` requires a supported browser and positive viewport dimensions. `TimeoutsConfig` uses milliseconds and defaults to 10,000 for actions and assertions and 30,000 for navigation.

To show the browser for one test run, use the command for your platform. Both examples leave your current shell settings unchanged.

**Windows (PowerShell 7)**

```powershell
pwsh -NoProfile -Command '$env:AppSettings__BrowserConfig__Headless = "false"; dotnet test'
```

**macOS (Zsh or Bash)**

```sh
AppSettings__BrowserConfig__Headless=false dotnet test
```

### Dependency injection

Reqnroll uses BoDi to inject the same `PlaywrightDriver` into the hooks and step definitions for each scenario. The hooks register the shared `AppSettings` instance. [SearchSteps](StepDefinitions/SearchSteps.cs) stores the search term in `ScenarioContext` so the navigation step can reuse it.

### Browser lifecycle and parallel execution

[PlaywrightDriver](Drivers/PlaywrightDriver.cs) launches one browser per test run. Each scenario or example gets its own browser context and page. The hooks close the context after each case, then close the browser and dispose Playwright at the end of the run.

The suite runs sequentially by default. The project does not enable NUnit parallel execution or expose a parallel execution switch in `appsettings.json`.

## Troubleshooting

- **Missing settings file** — Check that `appsettings.json` exists and rebuild. The build copies the file to `bin/Debug/net10.0/` by default.
- **Browser executable missing** — Rebuild and repeat the browser installation step after upgrading Playwright.
- **Non-empty Allure results directory** — Startup calls `Directory.Delete` without recursion. If a repeat run fails with “Directory not empty”, move the previous `allure-results` folder outside the build output before retrying.

To regenerate the HTML report from existing results, run the following command.

```sh
allure generate bin/Debug/net10.0/allure-results --clean --single-file -o TestReports/allure-report
```
