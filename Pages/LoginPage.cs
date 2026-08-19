using Microsoft.Playwright;

namespace TutorialsNinja.Playwright.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    // ========== Locators ==========
    private ILocator EmailInput => _page.Locator("#input-email");
    private ILocator PasswordInput => _page.Locator("#input-password");
    private ILocator LoginButton => _page.Locator("input[value='Login']");
    private ILocator MyAccountHeading => _page.Locator("#content h2").Filter(new() { HasText = "My Account" });

    private ILocator LogoutLink => _page.Locator("#top-links a").Filter(new() { HasText = "Logout" });
    private ILocator LogoutSuccessMessage => _page.GetByRole(AriaRole.Heading, new() { Name = "Account Logout" });
    private ILocator WarningMessage => _page.Locator(".alert-danger");

    // ========== Actions ==========
    public async Task LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task ExpectSuccessfulLoginAsync()
    {
        await Assertions.Expect(MyAccountHeading).ToBeVisibleAsync();
    }

    public async Task LogoutAsync()
    {
        // Open My Account dropdown
        await _page.Locator("#top-links a[title='My Account']").ClickAsync();

        // Click the Logout link inside the dropdown
        await LogoutLink.ClickAsync();
    }

    public async Task ExpectSuccessfulLogoutAsync()
    {
        await Assertions.Expect(LogoutSuccessMessage).ToBeVisibleAsync();
    }

    public async Task ExpectLoginWarningAsync()
    {
        await Assertions.Expect(WarningMessage).ToBeVisibleAsync();
    }
}