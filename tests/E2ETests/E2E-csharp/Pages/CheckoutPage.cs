using Microsoft.Playwright;

namespace E2E_csharp.Pages;

/// <summary>
/// Page Object for checkout and cart management tests
/// </summary>
public class CheckoutPage
{
    private readonly IPage _page;
    private readonly ILocator _checkoutButton;
    private readonly ILocator _clearCartButton;
    private readonly ILocator _removeOneButtons;
    public ILocator ProductCards { get; }
    public ILocator CheckoutMessage { get; }

    public CheckoutPage(IPage page)
    {
        _page = page;

        _checkoutButton = _page.GetByTestId("checkout-button");
        _clearCartButton = _page.GetByTestId("clear-cart");
        ProductCards = _page.GetByTestId("product-card");
        CheckoutMessage = _page.GetByTestId("checkout-message");
        _removeOneButtons = _page.GetByTestId("remove-item-button");
    }

    public async Task BuyProductsInCartAsync()
    {
        await _checkoutButton.ClickAsync();
    }

    public async Task ClearCartAsync()
    {
        await _clearCartButton.ClickAsync();
    }

    public async Task RemoveFirstItemFromCartAsync()
    {
        await _removeOneButtons.First.ClickAsync();
    }
}