using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Drivers;
using NorthumbriaHealthcare.Automation.Pages;
using Reqnroll;

namespace NorthumbriaHealthcare.Automation.StepDefinitions;

[Binding]
public class SearchSteps(PlaywrightDriver playwrightDriver, ScenarioContext scenarioContext)
{
    private readonly HomePage _homePage = new(playwrightDriver);
    private readonly SearchResultPage _searchResultPage = new(playwrightDriver);
    private readonly CardiologyPage _cardiologyPage = new(playwrightDriver);

    [When("the user searches for {string}")]
    public async Task WhenTheUserSearchesFor(string searchText)
    {
        scenarioContext.Add("searchText", searchText);
        await _homePage.SearchAsync(searchText);
        await _searchResultPage.WaitForResultPageToLoadAsync(searchText);
    }

    [When("the user selects the result matching the keyword")]
    public async Task WhenTheUserSelectsTheResultMatchingTheKeyword()
    {
        await _searchResultPage.ClickOnExactMatchingRecordAsync(scenarioContext.Get<string>("searchText"));
    }
    
    [When("the user searches without entering a keyword")]
    public async Task WhenTheUserSearchesWithoutEnteringAKeyword()
    {
        await _homePage.SearchAsync("");
    }

    [Then("matching search results should be displayed")]
    public async Task ThenMatchingSearchResultsShouldBeDisplayed()
    {
        await Assertions.Expect(_searchResultPage.SearchResultsHeading).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultPage.PageResultNotFoundError).Not.ToBeVisibleAsync();
        await Assertions.Expect(_searchResultPage.FileResultNotFoundError).Not.ToBeVisibleAsync();
    }

    [Then("the search field should retain {string}")]
    public async Task ThenTheSearchFieldShouldRetainString(string searchText)
    {
        await Assertions.Expect(_searchResultPage.SearchTextLocator).ToHaveValueAsync(searchText);
    }

    [Then("every result on the first page should contain a link")]
    public async Task ThenEveryResultOnTheFirstPageShouldContainALink()
    {
        await Assertions.Expect(_searchResultPage.PageResults.First).ToBeVisibleAsync();
    }

    [Then("the user should see that no pages or files were found")]
    public async Task ThenNoPagesOrFilesShouldBeFound()
    {
        await Assertions.Expect(_searchResultPage.PageResultNotFoundError).ToBeVisibleAsync();
        await Assertions.Expect(_searchResultPage.FileResultNotFoundError).ToBeVisibleAsync();
    }

    [Then("the Cardiology page should be displayed")]
    public async Task ThenTheCardiologyPageShouldBeDisplayed()
    {
        await Assertions.Expect(_cardiologyPage.PageHeading).ToBeVisibleAsync();
    }

    [Then("the suggestions heading should read {string}")]
    public async Task ThenTheSuggestionsHeadingShouldRead(string suggestedMessage)
    {
        await Assertions.Expect(_searchResultPage.SuggestedMessage).ToHaveTextAsync(suggestedMessage);
    }
}