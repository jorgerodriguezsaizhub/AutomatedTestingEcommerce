using Portfolio.Api.Hubs;
using Portfolio.Api.Services;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddSingleton<TestRunnerService>();
builder.Services.AddSingleton<CodeViewerService>();
builder.Services.AddSingleton<TestReportService>();
builder.Services.AddHttpClient();

var playwrightReportPath = "/mnt/storage-data/portfolio-qa/tests/E2ETests/E2E-ts/playwright-report";
// Ensure the report directory exists
Directory.CreateDirectory(playwrightReportPath);

var app = builder.Build();
app.UseDefaultFiles();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Force browsers and Cloudflare to revalidate static assets
        ctx.Context.Response.Headers.CacheControl = "no-cache";
    }
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(playwrightReportPath),
    RequestPath = "/reports/e2e-ts"
});

app.MapHub<TestRunnerHub>("/hubs/test-runner");

app.MapGet("/api/runner/status", (TestRunnerService runner) =>
{
    return Results.Ok(new { isRunning = runner.IsRunning });
});

app.MapPost("/api/runner/{suite}", (string suite, string? injectedBug, TestRunnerService runner) =>
{
    var response = runner.TryStartSuite(suite, injectedBug);

    switch (response)
    {
        case StartSuiteResult.Started:
            return Results.Accepted("/api/runner/status", new { message = "Starting Test execution" });
        case StartSuiteResult.AlreadyRunning:
            return Results.Conflict(new { message = "Already running execution" });
        case StartSuiteResult.InvalidSuite:
            return Results.BadRequest(new { message = "Trying to execute invalid suite" });
        case StartSuiteResult.InvalidBug:
            return Results.BadRequest(new { message = "Trying to inject invalid bug" });
        default:
            return Results.StatusCode(500);
    }
});

app.MapGet("/api/code/{flow}/{lang}", async (string flow, string lang, CodeViewerService codeViewerService) =>
{
    var result = await codeViewerService.GetCodeAsync(flow, lang);
    if (result == null)
    {
        return Results.NotFound(new { message = "Code file not found" });
    }
    else
    {
        return Results.Ok(new { flow, lang, fileName = result.Value.FileName, code = result.Value.Code });
    }
});

app.MapGet("/api/results/k6/{testType}", async (string testType, TestReportService testReportService) =>
{
    var result = await testReportService.GetReportAsync(testType);

    if (result == null)
    {
        return Results.NotFound(new { message = "Report file not found" });
    }
    else
    {
        return Results.Content(result.Value.Report, "application/json");
    }
});

app.MapGet("/api/results/e2e-ts", async (TestReportService reportService) =>
{
    var summary = await reportService.GetE2ESummaryAsync();
    return summary is null ? Results.NotFound() : Results.Ok(summary);
});

app.Run();