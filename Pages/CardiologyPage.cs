using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.Pages;

public class CardiologyPage(IPage page)
{
    public ILocator PageHeading =>
        page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Cardiology", Exact = true });
}