using System.Diagnostics;
using System.Text;
using Allure.Net.Commons;
using Microsoft.Playwright;
using static System.Diagnostics.Process;

namespace NorthumbriaHealthcare.Automation.Utilities;

public class AllureManager
{
    private static readonly string ProjectRootPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
    private static readonly string AllureResultsPath = Path.Combine(AppContext.BaseDirectory, "allure-results");
    private static readonly string AllureReportPath = Path.Combine(ProjectRootPath, "TestReports", "allure-report");

    public static void CleanupOldReports()
    {
        if (Directory.Exists(AllureResultsPath))
            Directory.Delete(AllureResultsPath, true);
    }

    public static void WriteEnvironmentInfo(string? browser, string? baseUrl, bool headless)
    {
        Directory.CreateDirectory(AllureResultsPath);

        string[] environmentInfo =
        [
            $"Browser : {browser}",
            $"Base URL : {baseUrl}",
            $"Headless : {headless}",
            $"Operating System : {Environment.OSVersion}",
            $"DotNet : {Environment.Version}",
            "Northumbria.AcceptanceTests.Framework : Playwright",
            "BDD.Framework : Reqnroll",
            "Test.Runner : NUnit"
        ];

        File.WriteAllLines(Path.Combine(AllureResultsPath, "environment.properties"), environmentInfo);
    }

    public static async Task GenerateHtmlReportAsync()
    {
        try
        {
            if (!Directory.Exists(AllureResultsPath))
                Console.WriteLine("Allure results directory not found.");
            
            // Generate standalone HTML report
            var processInfo = new ProcessStartInfo
            {
                WorkingDirectory = AppContext.BaseDirectory,
                UseShellExecute = false,
                CreateNoWindow = true,
                FileName = OperatingSystem.IsWindows() ? "cmd.exe" : "allure"
            };

            if (OperatingSystem.IsWindows())
            {
                processInfo.ArgumentList.Add("/c");
                processInfo.ArgumentList.Add("allure");
            }
            
            processInfo.ArgumentList.Add("generate");
            processInfo.ArgumentList.Add(AllureResultsPath);
            processInfo.ArgumentList.Add("--clean");
            processInfo.ArgumentList.Add("--single-file");
            processInfo.ArgumentList.Add("-o");
            processInfo.ArgumentList.Add(AllureReportPath);

            var process = Start(processInfo) ?? throw new InvalidOperationException("Unable to start allure reports.");
            await process.WaitForExitAsync();

            // autoload the generated allure report file at the end of execution
            var htmlReport = Path.Combine(AppContext.BaseDirectory, AllureReportPath, "index.html");
            Start(new ProcessStartInfo
            {
                FileName = htmlReport,
                UseShellExecute = true
            })!.Dispose();

            Console.WriteLine($"Allure report generated: {Path.Combine(AllureReportPath, "index.html")}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed to generate allure reports: {e.Message}");
        }
    }

    public static async Task AttachScreenshotAsync(IPage page)
    {
        var screenshot = await page.ScreenshotAsync(new PageScreenshotOptions
        {
            FullPage = true,
            Type = ScreenshotType.Png,
            Timeout = 10000
        });

        AllureApi.AddAttachment("Failure Screenshot", "image/png", screenshot, ".png");
    }

    public static void AttachText(string name, string content) =>
        AllureApi.AddAttachment(name, "text/plain", Encoding.UTF8.GetBytes(content), ".txt");
}