using System.Text.Json;

namespace Portfolio.Api.Services;

/// <summary>
/// Gathers test results data from previous tests
/// </summary>
public class TestReportService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";
    private const string E2EResultsRelativePath = "tests/E2ETests/E2E-ts/playwright-results.json";

    public record E2ESpecSummaryDto(
        string File,
        int Total,
        int Passed,
        int Failed,
        int Skipped,
        List<string> FailedTests
    );

    public record E2ESummaryDto(
        int Total,
        int Passed,
        int Failed,
        int Skipped,
        double DurationMs,
        List<E2ESpecSummaryDto> Specs
    );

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

    /// <summary>
    /// Reads Playwright's JSON report and returns a lightweight summary grouped by spec file.
    /// </summary>
    public async Task<E2ESummaryDto?> GetE2ESummaryAsync()
    {
        string fullPath = Path.Combine(RepoRoot, E2EResultsRelativePath);
        if (!File.Exists(fullPath))
        {
            return null;
        }

        string json = await File.ReadAllTextAsync(fullPath);
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;

        var specs = new List<E2ESpecSummaryDto>();

        if (root.TryGetProperty("suites", out JsonElement topSuites))
        {
            foreach (JsonElement fileSuite in topSuites.EnumerateArray())
            {
                string fileName = fileSuite.TryGetProperty("file", out JsonElement f)
                    ? f.GetString() ?? "unknown.spec.ts"
                    : "unknown.spec.ts";

                int passed = 0, failed = 0, skipped = 0;
                var failedTitles = new List<string>();

                CollectSuiteStats(fileSuite, ref passed, ref failed, ref skipped, failedTitles);

                specs.Add(new E2ESpecSummaryDto(
                    fileName,
                    passed + failed + skipped,
                    passed,
                    failed,
                    skipped,
                    failedTitles
                ));
            }
        }

        double durationMs = 0;
        if (root.TryGetProperty("stats", out JsonElement stats) &&
            stats.TryGetProperty("duration", out JsonElement dur))
        {
            durationMs = dur.GetDouble();
        }

        int totalPassed = specs.Sum(s => s.Passed);
        int totalFailed = specs.Sum(s => s.Failed);
        int totalSkipped = specs.Sum(s => s.Skipped);

        return new E2ESummaryDto(
            totalPassed + totalFailed + totalSkipped,
            totalPassed,
            totalFailed,
            totalSkipped,
            Math.Round(durationMs),
            specs
        );
    }

    private static void CollectSuiteStats(
        JsonElement suite,
        ref int passed,
        ref int failed,
        ref int skipped,
        List<string> failedTitles)
    {
        if (suite.TryGetProperty("specs", out JsonElement specs))
        {
            foreach (JsonElement spec in specs.EnumerateArray())
            {
                string title = spec.TryGetProperty("title", out JsonElement t)
                    ? t.GetString() ?? "Unnamed test"
                    : "Unnamed test";

                if (!spec.TryGetProperty("tests", out JsonElement tests)) continue;

                foreach (JsonElement test in tests.EnumerateArray())
                {
                    string status = test.TryGetProperty("status", out JsonElement st)
                        ? st.GetString() ?? ""
                        : "";

                    if (status is "expected" or "flaky") passed++;
                    else if (status == "skipped") skipped++;
                    else
                    {
                        failed++;
                        failedTitles.Add(title);
                    }
                }
            }
        }

        if (suite.TryGetProperty("suites", out JsonElement childSuites))
        {
            foreach (JsonElement child in childSuites.EnumerateArray())
            {
                CollectSuiteStats(child, ref passed, ref failed, ref skipped, failedTitles);
            }
        }
    }
}