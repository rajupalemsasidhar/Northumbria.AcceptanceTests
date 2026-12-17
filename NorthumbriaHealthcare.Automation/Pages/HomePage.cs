using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Pages;

public class HomePage
{
    private static IPage? _page;

    public HomePage(IPage page)
    {
        _page = page;
    }

    private ILocator BtnDeclineCookies => _page!.GetByText("Deny additional cookies");
    private ILocator BtnHideAccessibility => _page!.GetByRole(AriaRole.Button, new PageGetByRoleOptions
    {
        Name = "accessibility tools"
    });
    private ILocator SearchInput => _page!.GetByPlaceholder("What can we help you to find today?");

    private ILocator BtnSearch => _page!.GetByRole(AriaRole.Button, new PageGetByRoleOptions
    {
        Name = "Search",
        Exact = true
    });

    public async Task ClickOnDeclineCookiesAsync() => await BtnDeclineCookies.ClickAsync();

    public async Task HideAccessibilityAsync() => await BtnHideAccessibility.ClickAsync();
    
    public async Task EnterTextAndSearchAsync(string searchText)
    {
        await SearchInput.FillAsync(searchText);
        await BtnSearch.ClickAsync();
    }
}