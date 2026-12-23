using System.Text.Json;

namespace NorthumbriaHealthcare.Automation.TestData;

public class TestDataLoader
{
    public Dictionary<string, string> Homepage { get; init; } = new();

    public static TestDataLoader LoadTestData()
    {
        using var stream = typeof(TestDataLoader)
                               .Assembly
                               .GetManifestResourceStream("testData.json")
                           ?? throw new FileNotFoundException("testData.json file not found.");

        return JsonSerializer.Deserialize<TestDataLoader>(stream)
               ?? throw new FileLoadException("Not able to read testData.json file.");
    }
}