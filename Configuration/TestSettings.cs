namespace NorthumbriaHealthcare.Automation.Configuration;

public class TestSettings
{
    public static readonly string SectionName = "TestSettings";
    public string? Browser { get; set; }
    public bool HeadLessMode { get; set; }
    public string? BaseUrl { get; set; }
    public int ViewportWidth { get; set; }
    public int ViewportHeight { get; set; }
}