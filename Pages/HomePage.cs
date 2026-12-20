using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;

namespace NorthumbriaHealthcare.Automation.Pages;

public class HomePage(PlaywrightDriver driver)
{
    private readonly IPage _page = driver.Page;
        
    private ILocator BtnDeclineCookies => _page.GetByText("Deny additional cookies");

    private ILocator BtnHideAccessibility => _page.GetByRole(
        AriaRole.Button, new PageGetByRoleOptions { Name = "accessibility tools" });

    private ILocator SearchInput => _page.GetByPlaceholder("What can we help you to find today?");

    private ILocator SearchButton => _page.GetByRole(
        AriaRole.Button, new PageGetByRoleOptions { Name = "Search", Exact = true });
    
    public async Task ClickOnDeclineCookiesAsync() => await BtnDeclineCookies.ClickAsync();

    public async Task HideAccessibilityAsync() => await BtnHideAccessibility.ClickAsync();

    public async Task SearchAsync(string inputText)
    {
        await SearchInput.FillAsync(inputText);
        await SearchButton.ClickAsync();
    }
}