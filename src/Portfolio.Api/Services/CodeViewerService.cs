namespace Portfolio.Api.Services;

public class CodeViewerService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";
    private readonly Dictionary<(string flow, string language), string> _files = new()
    {
        {("login", "ts"), "tests/E2ETests/E2E-ts/tests/login.spec.ts"},
        {("login", "cs"), "tests/E2ETests/E2E-csharp/Tests/LoginTests.cs"},
        {("search", "ts"), "tests/E2ETests/E2E-ts/tests/search.spec.ts"},
        {("search", "cs"), "tests/E2ETests/E2E-csharp/Tests/SearchTests.cs"},
        {("catalogue", "ts"), "tests/E2ETests/E2E-ts/tests/catalogue.spec.ts"},
        {("catalogue", "cs"), "tests/E2ETests/E2E-csharp/Tests/CatalogueTests.cs"},
        {("checkout", "ts"), "tests/E2ETests/E2E-ts/tests/checkout.spec.ts"},
        {("checkout", "cs"), "tests/E2ETests/E2E-csharp/Tests/CheckoutTests.cs"}
    };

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