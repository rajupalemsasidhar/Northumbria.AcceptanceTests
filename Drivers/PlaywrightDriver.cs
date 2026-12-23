using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;

namespace NorthumbriaHealthcare.Automation.Drivers;

public class PlaywrightDriver
{
    private static IPlaywright _playwright;
    private static IBrowser _browser;
    private IBrowserContext _browserContext;
    private IPage _page;
    private bool _tracing;

    public IPage Page => _page ?? throw new InvalidOperationException("Page is not initialized.");

    public static async Task InitializeBrowserAsync(BrowserConfig browserConfig)
    {
        _playwright = await Playwright.CreateAsync();
        try
        {
            var browserType = browserConfig.Browser.Trim().ToLowerInvariant() switch
            {
                "chromium" => _playwright.Chromium,
                "firefox" => _playwright.Firefox,
                "webkit" => _playwright.Webkit,
                _ => throw new ArgumentException($"{browserConfig.Browser} browser is not supported.")
            };

            _browser = await browserType.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = browserConfig.Headless
            });
        }
        catch (Exception ex)
        {
            _playwright.Dispose();
            _playwright = null;
            Console.WriteLine($"Exception occured while initializing browser: {ex.Message}");
        }
    }

    public async Task InitializeContextAsync(AppSettings appSettings)
    {
        _browserContext = await _browser!.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = appSettings.ApplicationConfig.BaseUrl,
            RecordVideoDir = appSettings.ReportingConfig.CaptureVideoOnFailure
                ? appSettings.ReportingConfig.VideoDirectory
                : null,
            ViewportSize = new ViewportSize
            {
                Width = appSettings.BrowserConfig.ViewportWidth,
                Height = appSettings.BrowserConfig.ViewportHeight
            }
        });
        _browserContext.SetDefaultTimeout(appSettings.TimeoutsConfig.Action);
        _browserContext.SetDefaultNavigationTimeout(appSettings.TimeoutsConfig.Navigation);

        if (appSettings.ReportingConfig.CaptureTraceOnFailure)
        {
            await _browserContext.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true
            });

            _tracing = true;
        }

        _page = await _browserContext.NewPageAsync();
    }

    public async Task CloseContextAsync(ReportingConfig reportingConfig, bool failed)
    {
        if (_browserContext is null) return;

        try
        {
            if (_tracing)
            {
                var path = failed ? Path.Combine(reportingConfig.TraceDirectory, $"{Guid.NewGuid():N}.zip") : null;

                if (path is not null)
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                var options = new TracingStopOptions
                {
                    Path = path
                };
                await _browserContext.Tracing.StopAsync(options);

                if (path is not null)
                    Console.WriteLine($"Failure traces are saved to: {path}");
            }
        }
        finally
        {
            await _browserContext.CloseAsync();

            if (_page.Video is not null)
            {
                if (failed)
                    Console.WriteLine($"Failure video saved to: {await _page.Video.PathAsync()}");
                else
                    await _page.Video.DeleteAsync();
            }
        }
    }

    public static async Task CloseBrowserAsync()
    {
        try
        {
            if (_browser is not null)
                await _browser.CloseAsync();
        }
        finally
        {
            _playwright?.Dispose();
            _browser = null;
            _playwright = null;
        }
    }
}