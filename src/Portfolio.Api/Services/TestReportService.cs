namespace Portfolio.Api.Services;

public class TestReportService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";

    private readonly Dictionary<string, string> _performanceReports = new()
    {
        {"smoke", "tests/Performance/smoke-summary.json"},
        {"spike", "tests/Performance/spike-summary.json"}
    };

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