using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;

namespace NorthumbriaHealthcare.Automation.Pages;

public class SearchResultPage(PlaywrightDriver driver)
{
    private readonly IPage _page = driver.Page;
    
    public ILocator SuggestedMessage => _page.GetByText("You might also be interested in...");
    
    public ILocator SearchResultsHeading =>
        _page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Search Results" });
    
    public ILocator PageResultNotFoundError => _page.GetByText("No page results found.");

    public ILocator FileResultNotFoundError => _page.GetByText("No file results found.");

    public ILocator SearchTextLocator =>
        _page.GetByPlaceholder("Search", new PageGetByPlaceholderOptions { Exact = true });

    public ILocator PageResults => _page.Locator("#page-results ul.results");

    public async Task WaitForResultPageToLoadAsync(string searchText) {
        await _page.WaitForURLAsync($"**/search?query={searchText}#search-anchor");
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    public async Task ClickOnExactMatchingRecordAsync(string? searchedText) =>
        await PageResults
            .GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = $"{searchedText}", Exact = true })
            .ClickAsync();
}