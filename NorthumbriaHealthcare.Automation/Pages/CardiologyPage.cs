using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Pages;

public class CardiologyPage
{
    private static IPage? _page;

    public CardiologyPage(IPage page)
    {
        _page = page;
    }

    private ILocator PageHeading =>
        _page!.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Cardiology", Exact = true });

    public async Task<bool> GetPageHeadingAsync() => await PageHeading.IsVisibleAsync();
}