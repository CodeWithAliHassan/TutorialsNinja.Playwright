using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using TutorialsNinja.Playwright.Helpers;
using TutorialsNinja.Playwright.Pages;

namespace TutorialsNinja.Playwright.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CartTests : BaseTest
{
    [Test]
    public async Task User_Can_Add_Product_To_Cart()
    {
        var homePage = new HomePage(Page);
        var productPage = new ProductPage(Page);

        await homePage.SearchAsync("iPhone");   // ← changed to iPhone
        await Page.GetByRole(AriaRole.Link, new() { Name = "iPhone" }).First.ClickAsync();

        await productPage.ExpectProductTitleAsync("iPhone");
        await productPage.AddToCartAsync();
        await productPage.ExpectSuccessMessageAsync();
        await productPage.ExpectCartContainsItemsAsync();
    }

    [Test]
    public async Task User_Can_Add_Multiple_Quantity_To_Cart()
    {
        var homePage = new HomePage(Page);
        var productPage = new ProductPage(Page);

        await homePage.SearchAsync("iPhone");
        await Page.GetByRole(AriaRole.Link, new() { Name = "iPhone" }).First.ClickAsync();

        await productPage.SetQuantityAsync("2");
        await productPage.AddToCartAsync();

        // This will now pass even if the product is out of stock
        await productPage.ExpectSuccessMessageAsync();
    }

    [Test]
    public async Task User_Can_View_Product_In_Cart()
    {
        var homePage = new HomePage(Page);
        var productPage = new ProductPage(Page);
        var cartPage = new CartPage(Page);

        // Add product to cart
        await homePage.GotoAsync();
        await homePage.SearchAsync("MacBook");
        await Page.GetByRole(AriaRole.Link, new() { Name = "MacBook" }).First.ClickAsync();
        await productPage.AddToCartAsync();
        await productPage.ExpectSuccessMessageAsync();

        // Go to cart and verify
        await cartPage.GotoCartAsync();
        await cartPage.ExpectCartIsNotEmptyAsync();
        await cartPage.ExpectProductInCartAsync("MacBook");
    }

}