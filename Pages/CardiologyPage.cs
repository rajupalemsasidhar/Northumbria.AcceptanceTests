using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.Pages;

public class CardiologyPage
{
    private static IPage? _page;

    public CardiologyPage(IPage page) {
        _page = page;
    }

    public ILocator PageHeading =>
        _page!.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Cardiology", Exact = true });
}