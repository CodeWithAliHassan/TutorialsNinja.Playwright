using Microsoft.Playwright;

namespace TutorialsNinja.Playwright.Pages;

public class SearchResultsPage
{
    private readonly IPage _page;

    public SearchResultsPage(IPage page)
    {
        _page = page;
    }

    private ILocator SearchHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Search - MacBook" });
    private ILocator ProductCards => _page.Locator(".product-layout");

    public async Task ExpectSearchHeadingVisibleAsync()
    {
        await Assertions.Expect(SearchHeading).ToBeVisibleAsync();
    }

    public async Task ExpectProductsVisibleAsync(int expectedCount = 1)
    {
        await Assertions.Expect(ProductCards).ToHaveCountAsync(expectedCount);
    }
}