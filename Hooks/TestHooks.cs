using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Reporting;
using NorthumbriaHealthcare.Automation.TestData;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;

// [assembly: Parallelizable(ParallelScope.All)]
// [assembly: LevelOfParallelism(6)]
namespace NorthumbriaHealthcare.Automation.Hooks;

[Binding]
public class TestHooks(
    PlaywrightDriver playwrightDriver,
    IObjectContainer objectContainer,
    ScenarioContext scenarioContext)
{
    private static AppSettings _appSettings;
    private static TestDataLoader _testData;

    [BeforeTestRun]
    public static async Task InitializeTestRunAsync()
    {
        _appSettings = ConfigurationLoader.Load();
        _testData = TestDataLoader.LoadTestData();
        AllureManager.CleanupOldReports(_appSettings.ReportingConfig);
        AllureManager.WriteEnvironmentInfo(
            _appSettings.ApplicationConfig.BaseUrl,
            _appSettings.BrowserConfig.Browser,
            _appSettings.BrowserConfig.Headless,
            _appSettings.ReportingConfig);
        Assertions.SetDefaultExpectTimeout(_appSettings.TimeoutsConfig.Assertion);
        await PlaywrightDriver.InitializeBrowserAsync(_appSettings.BrowserConfig);
    }

    [BeforeScenario]
    public async Task InitializeScenarioAsync()
    {
        objectContainer.RegisterInstanceAs(_appSettings);
        objectContainer.RegisterInstanceAs(_testData);
        await playwrightDriver.InitializeContextAsync(_appSettings);
    }

    [AfterStep]
    public async Task CaptureFailureEvidenceAsync()
    {
        try
        {
            if (scenarioContext.TestError != null && _appSettings.ReportingConfig.CaptureScreenshotOnFailure)
            {
                if (!playwrightDriver.Page.IsClosed)
                {
                    await AllureManager.AttachScreenshotAsync(playwrightDriver.Page);
                    AllureManager.AttachText("Current URL", playwrightDriver.Page.Url);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unable to capture failure evidence: {ex.Message}");
        }
    }

    [AfterScenario]
    public async Task CleanupScenarioAsync() =>
        await playwrightDriver.CloseContextAsync(_appSettings.ReportingConfig, scenarioContext.TestError is not null);

    [AfterTestRun]
    public static async Task CleanupTestRunAsync()
    {
        try
        {
            await PlaywrightDriver.CloseBrowserAsync();
        }
        finally
        {
            if (_appSettings?.ReportingConfig is { GenerateReport: true })
            {
                var generated = await AllureManager.GenerateHtmlReportAsync(_appSettings.ReportingConfig);
                if (generated && _appSettings.ReportingConfig.OpenReport)
                    AllureManager.OpenGeneratedHtmlReport();
            }
        }
    }
}