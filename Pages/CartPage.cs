using Microsoft.Playwright;

namespace TutorialsNinja.Playwright.Pages;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
    }

    // ========== Locators ==========
    private ILocator CartTable => _page.Locator("#content form table");
    private ILocator CartItems => _page.Locator("#content form table tbody tr");
    private ILocator EmptyCartMessage => _page.GetByText("Your shopping cart is empty!");
    private ILocator CheckoutButton => _page.GetByRole(AriaRole.Link, new() { Name = "Checkout" });
    private ILocator ContinueShoppingButton => _page.GetByRole(AriaRole.Link, new() { Name = "Continue Shopping" });

    // ========== Actions ==========
    public async Task GotoCartAsync()
    {
        await _page.Locator("#cart > button").ClickAsync();          // open cart dropdown
        await _page.GetByRole(AriaRole.Link, new() { Name = "View Cart" }).ClickAsync();
    }

    public async Task ExpectProductInCartAsync(string productName)
    {
        await Assertions.Expect(CartItems.Filter(new() { HasText = productName })).ToBeVisibleAsync();
    }

    public async Task ExpectCartIsNotEmptyAsync()
    {
        await Assertions.Expect(EmptyCartMessage).Not.ToBeVisibleAsync();
        await Assertions.Expect(CartItems).Not.ToHaveCountAsync(0);
    }

    public async Task ExpectCartIsEmptyAsync()
    {
        await Assertions.Expect(EmptyCartMessage).ToBeVisibleAsync();
    }

    public async Task RemoveProductAsync(string productName)
    {
        var row = CartItems.Filter(new() { HasText = productName });
        await row.Locator("button[data-original-title='Remove']").ClickAsync();
    }
}