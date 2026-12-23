using Microsoft.Extensions.Configuration;

namespace NorthumbriaHealthcare.Automation.Configuration;

public static class ConfigurationLoader
{
    public static AppSettings Load()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true)
            .AddUserSecrets<AppSettings>()
            .AddEnvironmentVariables()
            .Build();

        var settings = configuration
                           .GetRequiredSection(AppSettings.SectionName)
                           .Get<AppSettings>()
                       ?? throw new InvalidOperationException("Unable to load appsettings.json.");
        ValidateConfiguration(settings);
        return settings;
    }

    private static void ValidateConfiguration(AppSettings appSettings)
    {
        var applicationConfig = appSettings?.ApplicationConfig ??
                                throw new InvalidOperationException("ApplicationConfig is required.");
        var browserConfig = appSettings.BrowserConfig ??
                            throw new InvalidOperationException("BrowserConfig is required.");
        var timeoutConfig = appSettings.TimeoutsConfig ??
                            throw new InvalidOperationException("TimeoutConfig is required.");
        
        if (!Uri.TryCreate(applicationConfig.BaseUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
            throw new InvalidOperationException("Baseurl must be a valid HTTP or HTTPS URL.");

        if (browserConfig.ViewportHeight <= 0 || browserConfig.ViewportWidth <= 0)
            throw new InvalidOperationException("ViewportHeight and ViewportWidth must be a positive.");

        if (string.IsNullOrWhiteSpace(browserConfig.Browser) ||
            browserConfig.Browser.Trim().ToLowerInvariant() is not ("chromium" or "firefox" or "webkit"))
            throw new InvalidOperationException($"Unsupported browser: {browserConfig.Browser}.");
        
        if(timeoutConfig is not { Action: > 0, Navigation: > 0, Assertion: > 0 })
            throw new InvalidOperationException("Action, Navigation and Assertion must be positive milliseconds.");
    }
}