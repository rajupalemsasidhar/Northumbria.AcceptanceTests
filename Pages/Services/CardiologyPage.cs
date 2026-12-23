using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;

namespace NorthumbriaHealthcare.Automation.Pages.Services;

public class CardiologyPage(PlaywrightDriver driver)
{
    private readonly IPage _page = driver.Page;

    public ILocator PageHeading =>
        _page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Cardiology", Exact = true });
}