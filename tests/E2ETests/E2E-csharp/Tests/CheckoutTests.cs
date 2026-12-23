using System.Text.RegularExpressions;
using E2E_csharp.Pages;

namespace E2E_csharp.Tests;

public class CheckoutTests: BaseE2ETests
{
    [Test]
    public async Task BuyOneProductOfEach()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        CheckoutPage checkoutPage = new CheckoutPage(Page);
        SuccessPage successPage = new SuccessPage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.AddToCartCurrentProductsAsync();
        await Expect(cataloguePage.CartCount).ToContainTextAsync("4");

        await cataloguePage.GoToCheckoutAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"checkout\.html"));

        await checkoutPage.BuyProductsInCartAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"success\.html"));

        await successPage.GoBackToCatalogueAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"catalogue\.html"));

        await Expect(cataloguePage.ProductCards.First).ToContainTextAsync("Stock: 4");
    }

    [Test]
    public async Task ClearCart()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        CheckoutPage checkoutPage = new CheckoutPage(Page);

        await cataloguePage.GoToAsync();
        await cataloguePage.AddToCartCurrentProductsAsync();
        await Expect(cataloguePage.CartCount).ToContainTextAsync("4");

        await cataloguePage.GoToCheckoutAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"checkout\.html"));

        await checkoutPage.ClearCartAsync();
        await Expect(checkoutPage.ProductCards).ToHaveCountAsync(0);
    }

    [Test]
    public async Task RemoveItemFromCart()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        CheckoutPage checkoutPage = new CheckoutPage(Page);

        await cataloguePage.GoToAsync();
        await cataloguePage.AddFirstItemToCartAsync();
        await Expect(cataloguePage.CartCount).ToHaveTextAsync("1");
        await cataloguePage.AddFirstItemToCartAsync();
        await Expect(cataloguePage.CartCount).ToHaveTextAsync("2");

        await cataloguePage.GoToCheckoutAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"checkout\.html"));

        await checkoutPage.RemoveFirstItemFromCartAsync();
        await Expect(checkoutPage.ProductCards.First).ToContainTextAsync("Amount: 1");
    }

    [Test]
    public async Task CheckoutFailure()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        CheckoutPage checkoutPage = new CheckoutPage(Page);

        await cataloguePage.GoToAsync();
        await cataloguePage.AddToCartCurrentProductsAsync();
        await Expect(cataloguePage.CartCount).ToHaveTextAsync("4");

        await cataloguePage.GoToCheckoutAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"checkout\.html"));

        await checkoutPage.ClearCartAsync();
        await Expect(checkoutPage.ProductCards).ToHaveCountAsync(0);

        await checkoutPage.BuyProductsInCartAsync();
        await Expect(checkoutPage.CheckoutMessage).ToHaveTextAsync("Checkout Failed");
    }
}