using System.Diagnostics;
using System.Text;
using Allure.Net.Commons;
using Microsoft.Playwright;

namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Utilities;

public class AllureReporting
{
    public static void WriteEnvironmentInfo(string? browser, string? baseUrl, bool headless)
    {
        var resultDirectory = Path.Combine(AppContext.BaseDirectory, "allure-results");
        Directory.CreateDirectory(resultDirectory);

        string[] environmentInfo =
        {
            $"Browser : {browser}",
            $"Base URL : {baseUrl}",
            $"Headless : {headless}",
            $"Operating System : {Environment.OSVersion}",
            $"DotNet : {Environment.Version}",
            "Automation.Framework : Playwright",
            "BDD.Framework : Reqnroll",
            "Test.Runner : NUnit"
        };
        
        File.WriteAllLines(Path.Combine(resultDirectory, "environment.properties"), environmentInfo);
    }

    public static async Task GenerateHtmlReportAsync()
    {
        var resultPath = Path.Combine(AppContext.BaseDirectory, "allure-results");
        var reportPath =  Path.Combine(AppContext.BaseDirectory, "allure-report");

        var processInfo = new ProcessStartInfo
        {
            FileName = "allure",
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        
        processInfo.ArgumentList.Add("Generate");
        processInfo.ArgumentList.Add(resultPath);
        processInfo.ArgumentList.Add("--clean");
        processInfo.ArgumentList.Add("--single-file");
        processInfo.ArgumentList.Add("-o");
        processInfo.ArgumentList.Add(reportPath);
        
        var process = Process.Start(processInfo) ?? throw new InvalidOperationException("Unable to start Allure CLI.");
        
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        
        await process.WaitForExitAsync();
        Console.WriteLine(await outputTask);

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(await errorTask);
        }
        
        Console.WriteLine($"Allure report generated: {Path.Combine(reportPath, "index.html")}");
    }
    
    public static async Task AttachScreenshotAsync(IPage page)
    {
        byte[] screenshot = await page.ScreenshotAsync(new()
        {
            FullPage = true,
            Type = ScreenshotType.Png,
            Timeout = 10000
        });
        
        AllureApi.AddAttachment("Failure Screenshot", "image/png", screenshot, ".png");
    }

    public static void AttachText(string name, string content)
    {
        AllureApi.AddAttachment(name, "text/plain", Encoding.UTF8.GetBytes(content), ".txt");
    }
}