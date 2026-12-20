using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.Pages;

public class HomePage(IPage page)
{
    private ILocator BtnDeclineCookies => page.GetByText("Deny additional cookies");

    private ILocator BtnHideAccessibility => page.GetByRole(
        AriaRole.Button, new PageGetByRoleOptions { Name = "accessibility tools" });

    private ILocator SearchInput => page.GetByPlaceholder("What can we help you to find today?");

    private ILocator BtnSearch => page.GetByRole(
        AriaRole.Button, new PageGetByRoleOptions { Name = "Search", Exact = true });
    
    public async Task ClickOnDeclineCookiesAsync() => await BtnDeclineCookies.ClickAsync();

    public async Task HideAccessibilityAsync() => await BtnHideAccessibility.ClickAsync();

    public async Task EnterTextToSearchAsync(string searchText) => await SearchInput.FillAsync(searchText);
    
    public async Task ClickOnSearchButtonAsync() => await BtnSearch.ClickAsync();
}