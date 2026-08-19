using Microsoft.Playwright;

namespace TutorialsNinja.Playwright.Pages;

public class RegisterPage
{
    private readonly IPage _page;

    public RegisterPage(IPage page)
    {
        _page = page;
    }

    // ========== Locators ==========
    private ILocator FirstNameInput => _page.Locator("#input-firstname");
    private ILocator LastNameInput => _page.Locator("#input-lastname");
    private ILocator EmailInput => _page.Locator("#input-email");
    private ILocator TelephoneInput => _page.Locator("#input-telephone");
    private ILocator PasswordInput => _page.Locator("#input-password");
    private ILocator ConfirmPasswordInput => _page.Locator("#input-confirm");
    private ILocator PrivacyPolicyCheckbox => _page.Locator("input[name='agree']");
    private ILocator ContinueButton => _page.Locator("input[value='Continue']");
    private ILocator SuccessHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Your Account Has Been Created!" });

    // ========== Actions ==========
    public async Task FillRegistrationFormAsync(
        string firstName,
        string lastName,
        string email,
        string telephone,
        string password)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await EmailInput.FillAsync(email);
        await TelephoneInput.FillAsync(telephone);
        await PasswordInput.FillAsync(password);
        await ConfirmPasswordInput.FillAsync(password);
    }

    public async Task AcceptPrivacyPolicyAsync()
    {
        await PrivacyPolicyCheckbox.CheckAsync();
    }

    public async Task ClickContinueAsync()
    {
        await ContinueButton.ClickAsync();
    }

    public async Task ExpectSuccessfulRegistrationAsync()
    {
        await Assertions.Expect(SuccessHeading).ToBeVisibleAsync();
    }
}