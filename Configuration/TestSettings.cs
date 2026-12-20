using Microsoft.Extensions.Configuration;

namespace NorthumbriaHealthcare.Automation.Configuration;

public class TestSettings
{
    public static readonly string SectionName = "TestSettings";
    public string? Browser { get; init; }
    public bool Headless { get; init; }
    public string? BaseUrl { get; init; }
    public int ViewportWidth { get; init; }
    public int ViewportHeight { get; init; }

    public static TestSettings Current => LoadTestSettings();

    private static TestSettings LoadTestSettings()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .AddUserSecrets<TestSettings>()
            .AddEnvironmentVariables()
            .Build();

        return configuration
                   .GetRequiredSection(TestSettings.SectionName)
                   .Get<TestSettings>() ?? 
               throw new InvalidOperationException("Unable to load appsettings.json.");
    }
}