using System.Text.Json;

namespace NorthumbriaHealthcare.Automation.Configuration;

public class TestData
{
    public Dictionary<string, string> Homepage { get; init; } = new();

    public static TestData LoadTestData()
    {
        using var stream = typeof(TestData).Assembly.GetManifestResourceStream("testData.json") ??
                           throw new FileNotFoundException("testData.json file not found.");

        return JsonSerializer.Deserialize<TestData>(stream) ??
               throw new FileLoadException("Not able to read testData.json file.");
    }
}