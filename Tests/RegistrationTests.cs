using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using TutorialsNinja.Playwright.Helpers;
using TutorialsNinja.Playwright.Pages;

namespace TutorialsNinja.Playwright.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class RegistrationTests : BaseTest
{
    [Test]
    public async Task User_Can_Register_Successfully()
    {
        // Generate unique email so the test can run multiple times
        string uniqueEmail = $"testuser_{DateTime.Now:yyyyMMddHHmmss}@example.com";

        var homePage = new HomePage(Page);
        var registerPage = new RegisterPage(Page);

        // Navigate to Register page
        await homePage.GotoAsync();
        await homePage.GoToRegisterAsync();

        // Fill the form
        await registerPage.FillRegistrationFormAsync(
            firstName: "Ali",
            lastName: "Hassan",
            email: uniqueEmail,
            telephone: "03001234567",
            password: "Test@1234"
        );

        // Accept privacy policy and submit
        await registerPage.AcceptPrivacyPolicyAsync();
        await registerPage.ClickContinueAsync();

        // Assert success
        await registerPage.ExpectSuccessfulRegistrationAsync();
    }
}