using E2E_csharp.Pages;

namespace E2E_csharp.Tests;

public class SearchTests : BaseE2ETests
{
    [Test]
    public async Task SearchValidProducts()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.SearchProductAsync("Amazing");
        await Expect(cataloguePage.AddToCartButtons).ToHaveCountAsync(1);
    }

    [Test]
    public async Task EmptySearch()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.SearchProductAsync("");
        await Expect(cataloguePage.AddToCartButtons).ToHaveCountAsync(4);
    }

    [Test]
    public async Task InvalidSearch()
    {
        CataloguePage cataloguePage = new CataloguePage(Page);
        await cataloguePage.GoToAsync();
        await cataloguePage.SearchProductAsync("fakeproduct");
        await Expect(cataloguePage.AddToCartButtons).ToHaveCountAsync(0);
    }
}