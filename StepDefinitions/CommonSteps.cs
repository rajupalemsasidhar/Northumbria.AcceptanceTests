using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using NorthumbriaHealthcare.Automation.TestData;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.StepDefinitions;

[Binding]
public class CommonSteps(
    PlaywrightDriver playwrightDriver,
    AppSettings appSettings,
    TestDataLoader testDataLoader)
{
    private readonly HomePage _homePage = new(playwrightDriver);

    [Given("the user is on the healthcare website")]
    public async Task GivenTheUserIsOnTheHealthcareWebsite()
    {
        testDataLoader.Homepage.TryGetValue("Title", out var title);
        await playwrightDriver.Page.GotoAsync(appSettings.ApplicationConfig.BaseUrl);
        await Assertions.Expect(playwrightDriver.Page).ToHaveTitleAsync(title ??
                                                                        throw new ArgumentNullException(null,
                                                                            "Title field is null or empty in testdata.json file."));
    }

    [Given("the user has declined optional cookies")]
    public async Task GivenTheUserHasDeclinedOptionalCookies()
    {
        await _homePage.DeclineCookiesAsync();
        await _homePage.HideAccessibilityAsync();
    }
}