namespace Portfolio.Api.Services;

/// <summary>
/// Gathers the text from test classes to show on web
/// </summary>
public class CodeViewerService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";
    private readonly Dictionary<(string flow, string language), string> _files = new()
    {
        {("unit-stock", "cs"), "tests/Ecommerce.Tests/UnitTests/InMemoryStockServiceTests.cs"},
        {("unit-payment", "cs"), "tests/Ecommerce.Tests/UnitTests/DummyPaymentGatewayTests.cs"},
        {("integration", "cs"), "tests/Ecommerce.Tests/IntegrationTests/EcommerceApiTests.cs"},
        {("login", "ts"), "tests/E2ETests/E2E-ts/tests/login.spec.ts"},
        {("login", "cs"), "tests/E2ETests/E2E-csharp/Tests/LoginTests.cs"},
        {("search", "ts"), "tests/E2ETests/E2E-ts/tests/search.spec.ts"},
        {("search", "cs"), "tests/E2ETests/E2E-csharp/Tests/SearchTests.cs"},
        {("catalogue", "ts"), "tests/E2ETests/E2E-ts/tests/catalogue.spec.ts"},
        {("catalogue", "cs"), "tests/E2ETests/E2E-csharp/Tests/CatalogueTests.cs"},
        {("checkout", "ts"), "tests/E2ETests/E2E-ts/tests/checkout.spec.ts"},
        {("checkout", "cs"), "tests/E2ETests/E2E-csharp/Tests/CheckoutTests.cs"},
        {("smoke", "js"), "tests/Performance/smoke-test.js"},
        {("spike", "js"), "tests/Performance/spike-test.js"}
    };

    /// <summary>
    /// Gets the text inside script files following a dictionary to ensure proper routes.
    /// </summary>
    public async Task<(string FileName, string Code)?> GetCodeAsync(string flow, string language)
    {
        var key = (flow.ToLower(), language.ToLower());
        if (!_files.TryGetValue(key, out string? relativePath))
        {
            return null;
        }

        string fullPath = Path.Combine(RepoRoot, relativePath);

        if (!File.Exists(fullPath))
        {
            return null;
        }

        string content = await File.ReadAllTextAsync(fullPath);
        string fileName = Path.GetFileName(fullPath);

        return (fileName, content);
    }
}