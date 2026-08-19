using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using TutorialsNinja.Playwright.Helpers;
using TutorialsNinja.Playwright.Pages;

namespace TutorialsNinja.Playwright.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HomePageTests : BaseTest
{
    [Test]
    public async Task HomePage_ShouldHaveCorrectTitle()
    {
        var homePage = new HomePage(Page);
        await homePage.GotoAsync();

        await Expect(Page).ToHaveTitleAsync("Your Store");
    }

    [Test]
    public async Task Search_ShouldReturnResults()
    {
        var homePage = new HomePage(Page);
        var searchResultsPage = new SearchResultsPage(Page);

        await homePage.GotoAsync();
        await homePage.SearchAsync("MacBook");

        await searchResultsPage.ExpectSearchHeadingVisibleAsync();
    }
}