using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.StepDefinitions;

[Binding]
public class CommonSteps(PlaywrightDriver playwrightDriver, TestSettings testSettings, TestData testData)
{
    private readonly HomePage _homePage = new(playwrightDriver);

    [Given("the user is on the healthcare website")]
    public async Task GivenTheUserIsOnTheHealthcareWebsite()
    {
        await playwrightDriver.Page.GotoAsync(testSettings.BaseUrl!);
        await Assertions.Expect(playwrightDriver.Page).ToHaveTitleAsync(testData.Homepage["Title"]);
    }

    [Given("the user has declined optional cookies")]
    public async Task GivenTheUserHasDeclinedOptionalCookies()
    {
        await _homePage.ClickOnDeclineCookiesAsync();
        await _homePage.HideAccessibilityAsync();
    }
}