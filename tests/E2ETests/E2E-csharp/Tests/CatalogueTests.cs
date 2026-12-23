using System.Text.RegularExpressions;

using E2E_csharp.Pages;

namespace E2E_csharp.Tests;

public class CatalogueTests : BaseE2ETests
{
    [Test]
    public async Task AddProductsToCart()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.AddToCartCurrentProductsAsync();
        await Expect(cataloguePage.CartCount).ToContainTextAsync("4");
    }

    [Test]
    public async Task Logout()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.LogoutAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"index\.html"));
    }
}