namespace Portfolio.Api.Services;

/// <summary>
/// Gathers test results data from previous tests
/// </summary>
public class TestReportService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";

    // Explicit allowlist prevents Path Traversal attacks by never concatenating raw user input into file paths.
    private readonly Dictionary<string, string> _performanceReports = new()
    {
        {"smoke", "tests/Performance/smoke-summary.json"},
        {"spike", "tests/Performance/spike-summary.json"}
    };

    /// <summary>
    /// Retrieves report data depending on the testype
    /// </summary>
    public async Task<(string FileName, string Report)?> GetReportAsync(string testType)
    {
        if (!_performanceReports.TryGetValue(testType.ToLower(), out string? relativePath))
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