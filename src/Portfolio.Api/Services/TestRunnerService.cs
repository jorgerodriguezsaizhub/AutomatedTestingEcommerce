using Microsoft.AspNetCore.SignalR;
using System.Diagnostics;
using Portfolio.Api.Hubs;

namespace Portfolio.Api.Services;

public enum StartSuiteResult
{
    Started,
    AlreadyRunning,
    InvalidSuite
}

public class TestRunnerService
{
    private readonly IHubContext<TestRunnerHub> _hubContext;
    private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

    public bool IsRunning => _lock.CurrentCount == 0;

    public TestRunnerService(IHubContext<TestRunnerHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public StartSuiteResult TryStartSuite(string suite)
    {
        string? arguments = suite switch
        {
            "unit-tests" => "compose run --rm unit-tests",
            "e2e-ts" => "compose run --rm e2e-ts npx playwright test",
            "e2e-cs" => "compose run --rm e2e-cs",
            "smoke" => "compose run --rm k6 run --summary-export=/k6-tests/smoke-summary.json /k6-tests/smoke-test.js",
            "spike" => "compose run --rm k6 run --summary-export=/k6-tests/spike-summary.json /k6-tests/spike-test.js",
            _ => null
        };

        if (arguments is null) return StartSuiteResult.InvalidSuite;
        if (!_lock.Wait(0)) return StartSuiteResult.AlreadyRunning;

        _ = Task.Run(() => ExecuteCommandAsync("docker", arguments));

        return StartSuiteResult.Started;
    }

    private async Task ReadStreamAsync(StreamReader reader)
    {
        string? line;
        while((line = await reader.ReadLineAsync()) != null)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveLog", line);
        }
    }

    private async Task ExecuteCommandAsync(string fileName, string arguments)
    {
        string finalStatus = "Failed";
        try
        {
            await _hubContext.Clients.All.SendAsync("ReceiveStatus", "Running");

            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = "/mnt/storage-data/portfolio-qa",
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
            await _hubContext.Clients.All.SendAsync("ReceiveStatus", finalStatus);
            _lock.Release();
        }
    }
}