# Northumbria Healthcare website search

These acceptance tests check whether visitors can find healthcare services on the [Northumbria Healthcare NHS Foundation Trust website](https://www.northumbria.nhs.uk/).

## Test coverage

The [feature file](Features/HealthcareWebsiteSearch.feature) defines one scenario outline with three examples and three standalone scenarios, for six test cases. Each case opens the home page.

| Scenario | Search term | Expected behaviour |
| --- | --- | --- |
| Find a service | `Cardiology`, `Diabetes`, `Pharmacy` (one case each) | The search box keeps the exact term, the first page shows at least one result and the no-results message stays hidden. |
| Search for an unknown topic | `Cardology` (deliberate misspelling) | The site displays “No page results found.” |
| Submit an empty search | Empty input | The site displays “You might also be interested in...” |
| Open a service page | `Cardiology` | The Cardiology link opens a page with the heading “Cardiology”. |

The [step definitions](StepDefinitions/WebsiteSearchSteps.cs) count results without validating every link. The navigation test selects the link by its exact name, so it can pass even if Cardiology appears further down the list.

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
| [Features/](Features/) | Search scenarios, shared background steps and example terms |
| [StepDefinitions/](StepDefinitions/) | C# bindings for Given, When and Then steps, including assertions |
| [Pages/](Pages/) | Locators and actions for the home, results and Cardiology pages |
| [Drivers/Driver.cs](Drivers/Driver.cs) | Creates and closes the Playwright browser, context and page |
| [Configuration/TestSettings.cs](Configuration/TestSettings.cs) | Typed settings for navigation and browser launch |
| [Hooks/HookInitialize.cs](Hooks/HookInitialize.cs) | Run setup, scenario lifecycle and failure handling |
| [Utilities/AllureManager.cs](Utilities/AllureManager.cs) | Report cleanup, environment details, attachments and HTML generation |
| `TestReports/` | Generated Allure HTML reports |
| [pipeline.yml](pipeline.yml) and [TestData/](TestData/) | Empty pipeline placeholder and JSON test data. The search outline reads its examples directly from the feature. |

## Local setup

### 1. Open the test project

Run all commands from the repository root, which contains [Northumbria.AcceptanceTests.csproj](Northumbria.AcceptanceTests.csproj).

### 2. Configure the website and browser

For optional local overrides, create `appsettings.Local.json` beside the project file. If it already exists, update the values you need. Keep this file out of version control.

```json
{
  "TestSettings": {
    "BaseUrl": "https://www.northumbria.nhs.uk/",
    "Browser": "chromium",
    "HeadLessMode": true,
    "ViewportWidth": 1440,
    "ViewportHeight": 900
  }
}
```

Set `HeadLessMode` to `false` to watch the browser. The driver passes the dimensions as a window-size launch argument. It disables Playwright's fixed viewport, so the content area can vary by browser.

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
dotnet test --filter "FullyQualifiedName~NavigateToASearchResult"
```

## Run from the IDE

Complete the browser installation and configuration above, open the project and build it. Rebuild after changing a feature file so the generated tests reflect the new scenarios.

- **Visual Studio** — Open **Test → Test Explorer**. Expand the test project, select a scenario or example row and choose **Run** or **Debug**. Use **Run All** for the suite.
- **JetBrains Rider** — Open **View → Tool Windows → Unit Tests**. Expand the project and select a test or the project node. Choose **Run** or **Debug**.

The search outline appears as three parameterized cases. Look for `SearchForHealthcareInformation` and expand it to select a single term. If discovery is empty, check the build output and compare with `dotnet test --list-tests`.

## Allure reports

NUnit shows the outcome in your terminal or IDE. With the Allure CLI installed, the test runner also generates and tries to open `TestReports/allure-report/index.html`.

On failure, the runner tries to attach a full-page screenshot and the current URL. **Save any reports you want to keep before the next run.** The runner clears previous raw results at startup.

## Framework architecture

[CommonSteps](StepDefinitions/CommonSteps.cs) opens the home page and checks its title. [HomePage](Pages/HomePage.cs) submits the search. [ResultPage](Pages/ResultPage.cs) waits for the search URL and DOM to load before the steps check the results or follow a link.

### Configuration

[HookInitialize](Hooks/HookInitialize.cs) loads the [TestSettings](Configuration/TestSettings.cs) object once per run from the build output. Later sources override earlier values for the same key.

1. Required `appsettings.json` supplies shared defaults.
2. Optional `appsettings.Local.json` supplies machine-specific values.
3. .NET user secrets apply when a user secrets ID is configured.
4. Environment variables take precedence.

To show the browser for one test run, use the command for your platform. Both examples leave your current shell settings unchanged.

**Windows (PowerShell 7)**

```powershell
pwsh -NoProfile -Command '$env:TestSettings__HeadLessMode = "false"; dotnet test'
```

**macOS (Zsh or Bash)**

```sh
TestSettings__HeadLessMode=false dotnet test
```

### Dependency injection

Reqnroll uses BoDi to inject the same `Driver` into the hooks and step definitions for each scenario. The hooks register the shared `TestSettings` instance. [WebsiteSearchSteps](StepDefinitions/WebsiteSearchSteps.cs) stores the search term in `ScenarioContext` so the navigation step can reuse it.

### Browser lifecycle and parallel execution

[Driver](Drivers/Driver.cs) starts a fresh browser, context and page for each scenario or example row. After each case, the hook closes the context and browser and disposes Playwright.

[HookInitialize.cs](Hooks/HookInitialize.cs) sets NUnit's assembly-wide `ParallelScope.All`, so scenarios can run concurrently by default. The runner determines the worker count. [appsettings.json](appsettings.json) controls browser settings only.

To run sequentially for one invocation, use the first command below. To allow two workers, use the second.

```sh
dotnet test -- NUnit.NumberOfTestWorkers=0
dotnet test -- NUnit.NumberOfTestWorkers=2
```

## Troubleshooting

- **Missing settings file** — Check that `appsettings.json` exists and rebuild. The build copies the file to `bin/Debug/net10.0/` by default.
- **Browser executable missing** — Rebuild and repeat the browser installation step after upgrading Playwright.

To regenerate the HTML report from existing results, run the following command.

```sh
allure generate bin/Debug/net10.0/allure-results --clean --single-file -o TestReports/allure-report
```
