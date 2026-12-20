using Microsoft.Playwright;
using NorthumbriaHealthcare.Automation.Configuration;

namespace NorthumbriaHealthcare.Automation.Drivers;

public class PlaywrightDriver
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private IPage? _page;

    public IPage Page => _page ?? throw new InvalidOperationException("Page is not initialized.");

    public static async Task InitializeBrowserAsync(TestSettings? testSettings)
    {
        _playwright = await Playwright.CreateAsync();
        try
        {
            var browserType = testSettings!.Browser!.Trim().ToLowerInvariant() switch
            {
                "chromium" => _playwright.Chromium,
                "firefox" => _playwright.Firefox,
                "webkit" => _playwright.Webkit,
                _ => throw new ArgumentException($"{testSettings.Browser} browser is not supported.")
            };
            
            _browser = await browserType.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = testSettings.Headless
            });
        }
        catch (Exception e)
        {
            _playwright.Dispose();
            _playwright = null;
            throw new Exception($"Exception occured while initializing browser: {e.Message}");
        }
    }
    
    public async Task InitializeContextAsync(TestSettings? testSettings)
    {
        _browserContext = await _browser!.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = testSettings!.BaseUrl,
            ViewportSize = new ViewportSize
            {
                Width = testSettings.ViewportWidth,
                Height = testSettings.ViewportHeight
            }
        });
        _page = await _browserContext.NewPageAsync();
    }

    public async Task CloseContextAsync()
    {
        if(_browserContext != null)
            await _browserContext.CloseAsync();
    }

    public static async Task CloseBrowserAsync()
    {
        try
        {
            if (_browser != null)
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