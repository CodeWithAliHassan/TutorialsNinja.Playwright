using Microsoft.Playwright;

namespace TutorialsNinja.Playwright.Pages;

public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page)
    {
        _page = page;
    }

    // Locators
    private ILocator SearchInput => _page.GetByPlaceholder("Search");
    private ILocator SearchButton => _page.Locator("button.btn-default");
    private ILocator MyAccountDropdown => _page.Locator("#top-links a[title='My Account']");
    private ILocator RegisterLink => _page.GetByRole(AriaRole.Link, new() { Name = "Register" });
    private ILocator LoginLink => _page.GetByRole(AriaRole.Link, new() { Name = "Login" });

    // Actions
    public async Task GotoAsync()
    {
        await _page.GotoAsync("https://tutorialsninja.com/demo/");
    }

    public async Task SearchAsync(string keyword)
    {
        await SearchInput.FillAsync(keyword);
        await SearchButton.ClickAsync();
    }

    public async Task GoToRegisterAsync()
    {
        await MyAccountDropdown.ClickAsync();
        await RegisterLink.ClickAsync();
    }

    public async Task GoToLoginAsync()
    {
        await MyAccountDropdown.ClickAsync();
        await LoginLink.ClickAsync();
    }
}