using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace E2E_csharp.Tests;

public class BaseE2ETests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions()
        {
            BaseURL = Environment.GetEnvironmentVariable("BASE_URL") ?? "https://fakeshop.jorlon.es"
        };
    }

    [SetUp]
    public async Task ResetShop()
    {
        await Page.APIRequest.PostAsync("/api/reset");
    }
}