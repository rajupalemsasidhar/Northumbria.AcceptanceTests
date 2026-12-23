using System.Diagnostics;
using System.Text;
using Allure.Net.Commons;
using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;
using static System.Diagnostics.Process;

namespace NorthumbriaHealthcare.Automation.Reporting;

public class AllureManager
{
    private static string _allureHtmlReportPath;

    public static void CleanupOldReports(ReportingConfig reportingConfig)
    {
        if (Directory.Exists(reportingConfig.AllureResultsDirectory))
            Directory.Delete(reportingConfig.AllureResultsDirectory, true);
    }

    public static void WriteEnvironmentInfo(string baseUrl, string browser, bool headless,
        ReportingConfig reportingConfig)
    {
        Directory.CreateDirectory(reportingConfig.AllureResultsDirectory);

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

        File.WriteAllLines(
            Path.Combine(reportingConfig.AllureResultsDirectory, "environment.properties"), environmentInfo);
    }

    public static async Task<bool> GenerateHtmlReportAsync(ReportingConfig reportingConfig)
    {
        if (!Directory.Exists(reportingConfig.AllureResultsDirectory))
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
            processInfo.ArgumentList.Add(reportingConfig.AllureResultsDirectory);
            processInfo.ArgumentList.Add("--clean");
            processInfo.ArgumentList.Add("--single-file");
            processInfo.ArgumentList.Add("-o");
            processInfo.ArgumentList.Add(reportingConfig.AllureReportDirectory);

            var process = Start(processInfo) ?? throw new InvalidOperationException("Unable to start allure reports.");
            await process.WaitForExitAsync();
            _allureHtmlReportPath = Path.Combine(reportingConfig.AllureReportDirectory, "index.html");
            Console.WriteLine($"Allure report generated: {reportingConfig.AllureReportDirectory}.index.html");
            process.Dispose();
            return File.Exists(_allureHtmlReportPath);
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