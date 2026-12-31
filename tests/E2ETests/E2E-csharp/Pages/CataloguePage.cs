using Microsoft.Playwright;

namespace E2E_csharp.Pages;

/// <summary>
/// Page Object for Catalogue test flow
/// </summary>
public class CataloguePage
{
    private readonly IPage _page;

    private readonly ILocator _searchProductInput;
    private readonly ILocator _searchProductButton;
    public ILocator ProductCards { get; }
    public ILocator AddToCartButtons { get; }

    private readonly ILocator _goToCheckoutButton;

    public ILocator CartCount { get; }

    private readonly ILocator _logoutButton;

    public CataloguePage(IPage page)
    {
        _page = page;

        _searchProductInput = _page.GetByTestId("search-product-input");
        _searchProductButton = _page.GetByTestId("search-product-button");
        ProductCards = _page.GetByTestId("product-card");
        AddToCartButtons = _page.GetByTestId("add-to-cart-button");
        _goToCheckoutButton = _page.GetByTestId("go-to-checkout-button");
        CartCount = _page.GetByTestId("cart-count");
        _logoutButton = _page.GetByTestId("log-out");
    }

    public async Task GoToAsync()
    {
        await _page.GotoAsync("/catalogue.html");
    }

    public async Task SearchProductAsync(string query)
    {
        await _searchProductInput.FillAsync(query);
        await _searchProductButton.ClickAsync();
    }

    public async Task AddToCartCurrentProductsAsync()
    {
        // Locator.AllAsync() does not auto-wait; wait for the first button so /api/products finishes rendering.
        await AddToCartButtons.First.WaitForAsync();
        foreach (ILocator button in await AddToCartButtons.AllAsync())
        {
            await button.ClickAsync();
        }
    }
    public async Task AddFirstItemToCartAsync()
    {
        await AddToCartButtons.First.ClickAsync();
    }

    public async Task GoToCheckoutAsync()
    {
        await _goToCheckoutButton.ClickAsync();
    }

    public async Task LogoutAsync()
    {
        await _logoutButton.ClickAsync();
    }
}