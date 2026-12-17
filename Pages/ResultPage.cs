using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.Pages;

public class ResultPage
{
    private static IPage? _page;

    public ResultPage(IPage page) {
        _page = page;
    }

    public ILocator SuggestedMessage => _page!.GetByText("You might also be interested in...");
    
    private ILocator LblSearchResults =>
        _page!.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Search Results" });

    private ILocator SearchTextLocator =>
        _page!.GetByPlaceholder("Search", new PageGetByPlaceholderOptions { Exact = true });

    private ILocator PageResults => _page!.Locator("#page-results ul.results");

    public ILocator PageResultNotFoundError => _page!.GetByText("No page results found.");

    private ILocator FileResultNotFoundError => _page!.GetByText("No file results found.");

    public async Task WaitForResultPageToLoadAsync(string searchText) {
        await _page!.WaitForURLAsync($"**/search?query={searchText}#search-anchor");
        await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    public async Task GetSearchResultsLabelAsync() => await LblSearchResults.IsVisibleAsync();

    public async Task<string> GetSearchedInputValueAsync() => await SearchTextLocator.InputValueAsync();

    public async Task<int> GetPageResultsCountAsync() => await PageResults.Locator(".search-result").CountAsync();

    public async Task<bool> ViewPageResultNotFoundErrorAsync() => await PageResultNotFoundError.IsVisibleAsync();

    public async Task<bool> ViewFileResultNotFoundErrorAsync() => await FileResultNotFoundError.IsVisibleAsync();

    public async Task ClickOnExactMatchingRecordAsync(string? searchedText) =>
        await PageResults
            .GetByRole(AriaRole.Link, new LocatorGetByRoleOptions { Name = $"{searchedText}", Exact = true })
            .ClickAsync();
}