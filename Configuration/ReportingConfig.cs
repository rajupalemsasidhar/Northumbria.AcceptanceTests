namespace NorthumbriaHealthcare.Automation.Configuration;

public class ReportingConfig
{
    public bool GenerateReport { get; init; }
    public bool OpenReport { get; init; }
    public bool CaptureScreenshotOnFailure { get; init; }
    public bool CaptureTraceOnFailure { get; init; }
    public bool CaptureVideoOnFailure { get; init; }
    public string VideoDirectory { get; init; }
    public string TraceDirectory { get; init; }
    public string AllureReportDirectory { get; init; }
    public string AllureResultsDirectory { get; init; }
}