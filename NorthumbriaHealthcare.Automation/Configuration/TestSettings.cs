namespace NorthumbriaHealthcare.Automation.tests.NorthumbriaHealthcare.AcceptanceTests.Configuration;

public class TestSettings
{
    public static readonly string SectionName = "TestSettings";
    public string? Browser { get; set; }
    public bool HeadLessMode { get; set; }
    public string? BaseUrl { get; set; }
}