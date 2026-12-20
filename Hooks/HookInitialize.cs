using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Reporting;
using Reqnroll;
using Reqnroll.BoDi;

namespace NorthumbriaHealthcare.Automation.Hooks;

[Binding]
public class HookInitialize(
    PlaywrightDriver playwrightDriver, 
    IObjectContainer objectContainer, 
    ScenarioContext scenarioContext)
{
    private static TestData? _testData;
    private static TestSettings? _testSettings;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        _testData = TestData.LoadTestData();
        _testSettings = TestSettings.Current;
        await PlaywrightDriver.InitializeBrowserAsync(_testSettings);
        AllureManager.CleanupOldReports();
        AllureManager.WriteEnvironmentInfo(_testSettings.Browser, _testSettings.BaseUrl, _testSettings.Headless);
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        objectContainer.RegisterInstanceAs(_testSettings);
        objectContainer.RegisterInstanceAs(_testData);
        await playwrightDriver.InitializeContextAsync(_testSettings);
    }

    [AfterStep]
    public async Task AfterStep()
    {
        try
        {
            if (scenarioContext.StepContext.TestError != null)
            {
                if (!playwrightDriver.Page.IsClosed)
                {
                    await AllureManager.AttachScreenshotAsync(playwrightDriver.Page);
                    AllureManager.AttachText("Current URL", playwrightDriver.Page.Url);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unable to capture failure evidence: {e.Message}");
        }
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        await playwrightDriver.CloseContextAsync();
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        try
        {
            await PlaywrightDriver.CloseBrowserAsync();
        }
        finally
        {
            await AllureManager.GenerateHtmlReportAsync();
        }
    }
}