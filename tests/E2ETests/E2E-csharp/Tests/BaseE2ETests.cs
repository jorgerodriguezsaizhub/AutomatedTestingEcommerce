using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace E2E_csharp.Tests;

/// <summary>
/// Base class configuring BaseURL and resetting store state before tests
/// </summary>
public abstract class BaseE2ETests : PageTest
{
    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions()
        {
            // Uses internal Docker URL inside containers; falls back to public URL for local runs.
            BaseURL = Environment.GetEnvironmentVariable("BASE_URL") ?? "https://fakeshop.jorlon.es"
        };
    }

    /// <summary>
    /// Restores stock via API before each test
    /// </summary>
    [SetUp]
    public async Task ResetShop()
    {
        await Page.APIRequest.PostAsync("/api/reset");
    }
}