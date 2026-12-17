using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.StepDefinitions;

[Binding]
public class CommonSteps(Driver driver, TestSettings testSettings)
{
    private readonly HomePage _homePage = new(driver.Page);

    [Given("the user navigates to the healthcare website")]
    public async Task GivenTheUserNavigatesToTheHealthcareWebsite()
    {
        await driver.Page.GotoAsync(testSettings.BaseUrl!);
        await Assertions.Expect(driver.Page).ToHaveTitleAsync("Home :: Northumbria Healthcare NHS Foundation Trust");
    }

    [Given("user declined the cookies")]
    public async Task GivenUserDeclinedTheCookies()
    {
        await _homePage.ClickOnDeclineCookiesAsync();
        await _homePage.HideAccessibilityAsync();
    }
}