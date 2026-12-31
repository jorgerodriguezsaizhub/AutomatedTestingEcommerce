using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;
using Portfolio.Api.Hubs;

namespace Portfolio.Api.Services;

public enum StartSuiteResult
{
    Started,
    AlreadyRunning,
    InvalidSuite,
    InvalidBug
}

/// <summary>
/// Handles Test execution from Portfolio Web
/// </summary>
public class TestRunnerService
{
    private const string RepoRoot = "/mnt/storage-data/portfolio-qa";
    private readonly IHubContext<TestRunnerHub> _hubContext;
    private readonly IHttpClientFactory _httpClientFactory;

    // prevents tests from being started if another is running
    private readonly SemaphoreSlim _lock = new(1, 1);
    string[] acceptedBugTypes = new string[] { "none", "checkout-500", "slow-products", "empty-products" };

    public bool IsRunning => _lock.CurrentCount == 0;

    public TestRunnerService(IHubContext<TestRunnerHub> hubContext, IHttpClientFactory httpClientFactory)
    {
        _hubContext = hubContext;
        _httpClientFactory = httpClientFactory;
    }

/// <summary>
/// Starts suites depending on the parameters given and injects bugs if any.
/// </summary>
    public StartSuiteResult TryStartSuite(string suite, string? injectedBug)
    {
        string normalizedBug = string.IsNullOrWhiteSpace(injectedBug) ? "none" : injectedBug.ToLowerInvariant();
        if (!acceptedBugTypes.Contains(normalizedBug)) return StartSuiteResult.InvalidBug;
        string? arguments = suite switch
        {
            "unit-tests" => "compose run --rm unit-tests",
            "e2e-ts" => "compose run --rm e2e-ts",
            "e2e-cs" => "compose run --rm e2e-cs",
            "smoke" => "compose run --rm k6 run --summary-export=/k6-tests/smoke-summary.json /k6-tests/smoke-test.js",
            "spike" => "compose run --rm k6 run --summary-export=/k6-tests/spike-summary.json /k6-tests/spike-test.js",
            _ => null
        };

        if (arguments is null) return StartSuiteResult.InvalidSuite;
        if (!_lock.Wait(0)) return StartSuiteResult.AlreadyRunning;

        // Fire-and-forget pattern so the HTTP endpoint returns 202 Accepted immediately while SignalR streams logs.
        _ = Task.Run(() => ExecuteCommandAsync("docker", arguments, normalizedBug));

        return StartSuiteResult.Started;
    }

    private async Task ReadStreamAsync(StreamReader reader)
    {
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLog", line);
        }
    }

    private async Task ExecuteCommandAsync(string fileName, string arguments, string injectedBug)
    {
        string finalStatus = "Failed";
        bool hasBug = injectedBug != "none";
        try
        {
            await _hubContext.Clients.All.SendAsync("ReceiveStatus", "Running");

            if (hasBug)
            {
                await SetChaosModeAsync(injectedBug);
                await _hubContext.Clients.All.SendAsync("ReceiveLog", $"Injecting Bug: {injectedBug}");
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = RepoRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();

            Task outputTask = ReadStreamAsync(process.StandardOutput);
            Task errorTask = ReadStreamAsync(process.StandardError);

            await Task.WhenAll(outputTask, errorTask);
            await process.WaitForExitAsync();

            finalStatus = process.ExitCode == 0 ? "Passed" : "Failed";
        }
        catch (Exception ex)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLog", $"Error: {ex.Message}");
        }
        finally
        {
            // restores Store to avoid leaving bugs active in case of crash
            if (hasBug)
            {
                try
                {
                    await SetChaosModeAsync("none");
                    await _hubContext.Clients.All.SendAsync("ReceiveLog", "Store restored to healthy state");
                }
                catch (Exception ex)
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveLog", $"Error: {ex.Message}");
                }
            }
            await _hubContext.Clients.All.SendAsync("ReceiveStatus", finalStatus);
            _lock.Release();
        }
    }

    private async Task SetChaosModeAsync(string mode)
    {
        var client = _httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, $"http://ecommerce:8080/api/chaos/{mode}");
        request.Headers.Add("X-Chaos-Key", Environment.GetEnvironmentVariable("CHAOS_SECRET_KEY"));

        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}