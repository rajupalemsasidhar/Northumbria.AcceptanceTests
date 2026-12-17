using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;

namespace NorthumbriaHealthcare.Automation.Drivers;

public class Driver
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private IPage? _page;

    public IPage Page => _page ?? throw new InvalidOperationException("Browser is not initialized.");

    public async Task InitializePlaywright(TestSettings? testSettings)
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await CreateBrowserAsync(_playwright, testSettings);

        _browserContext = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = ViewportSize.NoViewport
        });

        _page = await _browserContext.NewPageAsync();
    }

    public async Task CloseBrowserAsync()
    {
        try
        {
            if (_browserContext != null)
                await _browserContext.CloseAsync();
        }
        finally
        {
            try
            {
                if (_browser != null)
                    await _browser.CloseAsync();
            }
            finally
            {
                _playwright?.Dispose();
            }
        }
    }

    private async Task<IBrowser> CreateBrowserAsync(IPlaywright playwright, TestSettings? testSettings)
    {
        var options = new BrowserTypeLaunchOptions
        {
            Headless = testSettings!.HeadLessMode,
            Args =
            [
                //"--window-position=0,0",
                $"--window-size={testSettings.ViewportWidth},{testSettings.ViewportHeight}"
            ]
        };

        return testSettings.Browser!.Trim().ToLowerInvariant() switch
        {
            "chromium" => await playwright.Chromium.LaunchAsync(options),
            "firefox" => await playwright.Firefox.LaunchAsync(options),
            "webkit" => await playwright.Webkit.LaunchAsync(options),
            _ => throw new ArgumentException($"{testSettings.Browser} browser is not supported.")
        };
    }
}