using Microsoft.Extensions.Configuration;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Utilities;
using Reqnroll;
using Reqnroll.BoDi;

namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Hooks;

[Binding]
public class HookInitialize(Driver driver, IObjectContainer objectContainer, ScenarioContext scenarioContext)
{
    private static TestSettings? _testSettings;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        BuildTestConfigurationAsync();
        AllureReporting.WriteEnvironmentInfo(_testSettings!.Browser, _testSettings.BaseUrl, _testSettings.HeadLessMode);
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        objectContainer.RegisterInstanceAs(_testSettings);
        await driver.InitializePlaywright(_testSettings);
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
                    await AllureReporting.AttachScreenshotAsync(driver.Page);
                    AllureReporting.AttachText("Current URL", driver.Page.Url);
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
    }

    private static void BuildTestConfigurationAsync()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: false, reloadOnChange: true)
            .AddUserSecrets<TestSettings>()
            .AddEnvironmentVariables()
            .Build();

        _testSettings = configuration.GetRequiredSection(TestSettings.SectionName).Get<TestSettings>() ??
                        throw new InvalidOperationException("Unable to load appsettings.json.");
        ;
    }
}