namespace NorthumbriaHealthcare.Automation.Configuration;

public class BrowserConfig
{
    public string Browser { get; init; }
    public bool Headless { get; init; }
    public int ViewportWidth { get; init; }
    public int ViewportHeight { get; init; }
}