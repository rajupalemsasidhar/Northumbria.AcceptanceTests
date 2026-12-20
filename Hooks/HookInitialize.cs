using Microsoft.Extensions.Configuration;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Utilities;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.BoDi;

// [assembly:Parallelizable(ParallelScope.All)]
// [assembly:LevelOfParallelism(2)]
namespace NorthumbriaHealthcare.Automation.Hooks;

[Binding]
public class HookInitialize(
    Driver driver, 
    IObjectContainer objectContainer, 
    ScenarioContext scenarioContext)
{
    private static TestSettings? _testSettings;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        BuildTestConfigurationAsync();
        AllureManager.CleanupOldReports();
        AllureManager.WriteEnvironmentInfo(_testSettings!.Browser, _testSettings.BaseUrl, _testSettings.HeadLessMode);
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        objectContainer.RegisterInstanceAs(_testSettings);
        await driver.InitializePlaywright(_testSettings);
    }

    [AfterStep]
    public async Task AfterStep()
    {
        try
        {
            if (scenarioContext.StepContext.TestError != null)
            {
                if (!driver.Page.IsClosed)
                {
                    await AllureManager.AttachScreenshotAsync(driver.Page);
                    AllureManager.AttachText("Current URL", driver.Page.Url);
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
        try
        {
            if (scenarioContext.TestError != null)
            {
                if (!driver.Page.IsClosed)
                {
                    await AllureManager.AttachScreenshotAsync(driver.Page);
                    AllureManager.AttachText("Current URL", driver.Page.Url);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unable to capture failure evidence: {e.Message}");
        }
        finally
        {
            await driver.CloseBrowserAsync();
        }
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        await AllureManager.GenerateHtmlReportAsync();
    }

    private static void BuildTestConfigurationAsync()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddUserSecrets<TestSettings>()
            .AddEnvironmentVariables()
            .Build();

        _testSettings = configuration.GetRequiredSection(TestSettings.SectionName).Get<TestSettings>() ??
                        throw new InvalidOperationException("Unable to load appsettings.json.");
    }
}