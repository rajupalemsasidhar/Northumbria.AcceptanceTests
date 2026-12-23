using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using NorthumbriaHealthcare.Automation.Pages.Services;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.StepDefinitions;

[Binding]
public class SearchSteps(PlaywrightDriver playwrightDriver, ScenarioContext scenarioContext)
{
    private readonly HomePage _homePage = new(playwrightDriver);
    private readonly SearchResultsPage _searchResultsPage = new(playwrightDriver);
    private readonly CardiologyPage _cardiologyPage = new(playwrightDriver);

    [When("the user searches for {string}")]
    public async Task WhenTheUserSearchesFor(string keyword)
    {
        scenarioContext.Add("keyword", keyword);
        await _homePage.SearchAsync(keyword);
        await _searchResultsPage.WaitForResultPageToLoadAsync(keyword);
    }

    [When("the user selects the result matching the keyword")]
    public async Task WhenTheUserSelectsTheResultMatchingTheKeyword()
    {
        await _searchResultsPage.SelectExactResultAsync(scenarioContext.Get<string>("keyword"));
    }

    [When("the user searches without entering a keyword")]
    public async Task WhenTheUserSearchesWithoutEnteringAKeyword()
    {
        await _homePage.SearchAsync("");
    }

    [Then("matching search results should be displayed")]
    public async Task ThenMatchingSearchResultsShouldBeDisplayed()
    {
        var keyword = scenarioContext.Get<string>("keyword");
        var matches = _searchResultsPage.ResultsWithLinks.Filter(new LocatorFilterOptions
        {
            HasText = keyword
        });
        await Assertions.Expect(matches.First).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultsPage.SearchResultsHeading).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultsPage.PageResultNotFoundError).Not.ToBeVisibleAsync();
        await Assertions.Expect(_searchResultsPage.FileResultNotFoundError).Not.ToBeVisibleAsync();
    }

    [Then("the search field should retain {string}")]
    public async Task ThenTheSearchFieldShouldRetainKeyword(string keyword)
    {
        await Assertions.Expect(_searchResultsPage.SearchInput).ToHaveValueAsync(keyword);
    }

    [Then("every result on the first page should contain a link")]
    public async Task ThenEveryResultOnTheFirstPageShouldContainALink()
    {
        await Assertions.Expect(_searchResultsPage.PageResults.First).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultsPage.ResultsWithoutLinks).ToHaveCountAsync(0);
    }

    [Then("the user should see that no pages or files were found")]
    public async Task ThenNoPagesOrFilesShouldBeFound()
    {
        await Assertions.Expect(_searchResultsPage.PageResultNotFoundError).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultsPage.FileResultNotFoundError).ToBeVisibleAsync();
    }

    [Then("the Cardiology page should be displayed")]
    public async Task ThenTheCardiologyPageShouldBeDisplayed()
    {
        await Assertions.Expect(_cardiologyPage.PageHeading).ToBeVisibleAsync();
    }

    [Then("the suggestions heading should read {string}")]
    public async Task ThenTheSuggestionsHeadingShouldRead(string suggestedMessage)
    {
        await Assertions.Expect(_searchResultsPage.SuggestedHeading).ToHaveTextAsync(suggestedMessage);
    }
}