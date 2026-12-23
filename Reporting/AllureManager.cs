using System.Diagnostics;
using System.Text;
using Allure.Net.Commons;
using Microsoft.Playwright;
using static System.Diagnostics.Process;

namespace NorthumbriaHealthcare.Automation.Reporting;

public class AllureManager
{
    private static readonly string ProjectRootPath =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

    private static readonly string AllureResultsPath = Path.Combine(AppContext.BaseDirectory, "allure-results");
    private static readonly string AllureReportPath = Path.Combine(ProjectRootPath, "TestReports", "allure-report");
    private static string _allureHtmlReportPath;

    public static void CleanupOldReports()
    {
        if (Directory.Exists(AllureResultsPath))
            Directory.Delete(AllureResultsPath, true);
    }

    public static void WriteEnvironmentInfo(string baseUrl, string browser, bool headless)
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

    public static async Task<bool> GenerateHtmlReportAsync()
    {
        if (!Directory.Exists(AllureResultsPath))
        {
            Console.WriteLine("Allure results directory not found.");
            return false;
        }

        try
        {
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
            Console.WriteLine($"Allure report generated: {Path.Combine(AllureReportPath, "index.html")}");
            _allureHtmlReportPath = Path.Combine(AppContext.BaseDirectory, AllureReportPath, "index.html");
            return process.ExitCode == 0 && File.Exists(_allureHtmlReportPath);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed to generate allure reports: {e.Message}");
            return false;
        }
    }

    public static void OpenGeneratedHtmlReport()
    {
        try
        {
            Start(new ProcessStartInfo
            {
                FileName = _allureHtmlReportPath,
                UseShellExecute = true
            })!.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to open allure reports: {ex.Message}");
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