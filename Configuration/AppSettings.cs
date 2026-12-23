namespace NorthumbriaHealthcare.Automation.Configuration;

public class AppSettings
{
    public static readonly string SectionName = "AppSettings";
    public ApplicationConfig ApplicationConfig { get; init; }
    public BrowserConfig BrowserConfig { get; init; }
    public TimeoutsConfig TimeoutsConfig { get; init; }
    public ReportingSettings ReportingConfig { get; init; } = new();
}