using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;

namespace NorthumbriaHealthcare.Automation.Pages;

public class SearchResultsPage(PlaywrightDriver driver)
{
    private readonly IPage _page = driver.Page;

    public ILocator SuggestedHeading => _page.GetByText("You might also be interested in...");

    public ILocator SearchResultsHeading =>
        _page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Search Results" });

    public ILocator PageResultNotFoundError => _page.GetByText("No page results found.");

    public ILocator FileResultNotFoundError => _page.GetByText("No file results found.");

    public ILocator SearchInput => _page.GetByPlaceholder("Search", new PageGetByPlaceholderOptions { Exact = true });

    public ILocator PageResults => _page.Locator("#page-results").GetByRole(AriaRole.Listitem);

    public ILocator ResultsWithoutLinks => PageResults.Filter(new LocatorFilterOptions
    {
        HasNot = _page.GetByRole(AriaRole.Link)
    });

    public ILocator ResultsWithLinks => PageResults.Filter(new LocatorFilterOptions
    {
        Has = _page.GetByRole(AriaRole.Link)
    });

    public async Task WaitForResultPageToLoadAsync(string searchText)
    {
        await _page.WaitForURLAsync(url => 
            Uri.TryCreate(url, UriKind.Absolute, out var uri) 
            && uri.AbsolutePath.TrimEnd('/') == "/search" 
            && System.Web.HttpUtility.ParseQueryString(uri.Query)["query"] == searchText, new PageWaitForURLOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded
            });
    }

    public async Task SelectExactResultAsync(string searchedText) =>
        await PageResults
            .GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = $"{searchedText}", Exact = true })
            .ClickAsync();
}