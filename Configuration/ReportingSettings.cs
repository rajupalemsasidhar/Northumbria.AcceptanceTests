namespace NorthumbriaHealthcare.Automation.Configuration;

public class ReportingSettings
{
    public bool GenerateReport { get; init; }
    public bool OpenReport { get; init; }
    public bool CaptureScreenshotOnFailure { get; init; }
    public bool CaptureTraceOnFailure { get; init; }
    public bool RecordVideo { get; init; }
}