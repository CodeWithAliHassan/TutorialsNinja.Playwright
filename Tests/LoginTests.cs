using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using TutorialsNinja.Playwright.Helpers;
using TutorialsNinja.Playwright.Pages;

namespace TutorialsNinja.Playwright.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class LoginTests : BaseTest
{
    // ⚠️ Change these credentials to a real account you created during registration
    private const string ValidEmail = "zkhbandesha99@gmail.com";
    private const string ValidPassword = "Test@12345";

    [Test]
    public async Task User_Can_Login_Successfully()
    {
        var homePage = new HomePage(Page);
        var loginPage = new LoginPage(Page);

        await homePage.GotoAsync();
        await homePage.GoToLoginAsync();

        await loginPage.LoginAsync(ValidEmail, ValidPassword);
        await loginPage.ExpectSuccessfulLoginAsync();
    }

    [Test]
    public async Task User_Can_Login_And_Logout()
    {
        var homePage = new HomePage(Page);
        var loginPage = new LoginPage(Page);

        await homePage.GotoAsync();
        await homePage.GoToLoginAsync();

        await loginPage.LoginAsync(ValidEmail, ValidPassword);
        await loginPage.ExpectSuccessfulLoginAsync();

        await loginPage.LogoutAsync();
        await loginPage.ExpectSuccessfulLogoutAsync();
    }

    [Test]
    public async Task Login_With_Invalid_Credentials_Shows_Warning()
    {
        var homePage = new HomePage(Page);
        var loginPage = new LoginPage(Page);

        await homePage.GotoAsync();
        await homePage.GoToLoginAsync();

        await loginPage.LoginAsync("wrong@email.com", "WrongPassword123");
        await loginPage.ExpectLoginWarningAsync();
    }
}