using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using NUnit.Framework;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.StepDefinitions;

[Binding]
public class WebsiteSearchSteps(Driver driver)
{
    private readonly HomePage _homePage = new(driver.Page);
    private readonly ResultPage _resultPage = new(driver.Page);
    private readonly CardiologyPage _cardiologyPage = new(driver.Page);
    private string? _searchText;

    [When("the user searches for {string}")]
    public async Task WhenTheUserSearchesFor(string searchText)
    {
        _searchText = searchText;
        await _homePage.EnterTextAndSearchAsync(searchText);
        await _resultPage.WaitForResultPageToLoadAsync(searchText);
    }
    
    [When("the user selects the first search result")]
    public async Task WhenTheUserSelectsTheFirstSearchResult()
    {
        await _resultPage.ClickOnExactMatchingRecordAsync(_searchText);
    }

    [Then("search results should be displayed")]
    public async Task ThenSearchResultsShouldBeDisplayed()
    {
        await _resultPage.GetSearchResultsLabelAsync();
        var isSearchFailed = await _resultPage.ViewPageResultNotFoundErrorAsync();
        Assert.IsFalse(isSearchFailed, "Search results is not displayed.");
    }

    [Then("the search input should contain {string}")]
    public async Task ThenTheSearchInputShouldContain(string searchText)
    {
        var isSearchInputMatches = await _resultPage.GetSearchedInputValueAsync();
        Assert.AreEqual(searchText, isSearchInputMatches,
            $"Search input doesn't match, actual: {isSearchInputMatches}, expected: {searchText}");
    }

    [Then("all search results on the first page should contain links")]
    public async Task ThenAllSearchResultsOnTheFirstPageShouldContainLinks()
    {
        var pageResultsCount = await _resultPage.GetPageResultsCountAsync();
        Assert.Greater(pageResultsCount, 0, "Page search results count should be greater than zero.");
    }

    [Then("a no results message should be displayed")]
    public async Task ThenANoResultsMessageShouldBeDisplayed()
    {
        var isSearchFailed = await _resultPage.ViewPageResultNotFoundErrorAsync();
        Assert.IsTrue(isSearchFailed, "Search results is displaying.");
    }

    [Then("the selected healthcare information should be displayed")]
    public async Task ThenTheSelectedHealthcareInformationShouldBeDisplayed()
    {
        var isCardiologyPageLoaded = await _cardiologyPage.GetPageHeadingAsync();
        Assert.IsTrue(isCardiologyPageLoaded, _searchText, "Page headings are mis-matching.");
    }
}