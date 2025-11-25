using QuoteAutomationFramework.Utilities;

public static class CsvDataReader
{
    private static readonly List<Dictionary<string, string>> Rows = new();

    static CsvDataReader()
    {
        LoadCsv();
    }

    private static void LoadCsv()
    {
        try
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var relative = ConfigReader.GetValue("TestData:CsvPath") ?? "TestData/TestData.csv";
            var path = Path.Combine(baseDir, relative);

            Logger.Info($"Loading CSV: {path}");

            if (!File.Exists(path))
            {
                Logger.Error($"CSV not found: {path}");
                return;
            }

            var lines = File.ReadAllLines(path);
            if (lines.Length < 2)
            {
                Logger.Error("CSV has no data rows");
                return;
            }

            var headers = lines[0].Split(',', StringSplitOptions.None)
                                  .Select(h => h.Trim())
                                  .ToList();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var values = lines[i].Split(',', StringSplitOptions.None);

                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (int j = 0; j < headers.Count; j++)
                {
                    string value = j < values.Length ? values[j].Trim() : string.Empty;
                    row[headers[j]] = value;
                }

                Rows.Add(row);
            }

            Logger.Info($"Loaded {Rows.Count} CSV rows");
        }
        catch (Exception ex)
        {
            Logger.Error("Error loading CSV", ex);
        }
    }

    public static Dictionary<string, string> GetRowByScenarioType(string scenarioType)
    {
        // Normalize scenarioType input (sanitize and clean)
        string normalized = new string(
            scenarioType
                .Where(c => !char.IsControl(c))       // remove hidden control chars
                .ToArray()
        ).Trim().ToLowerInvariant();

        Logger.Info($"Normalized scenarioType = '{normalized}'");

        var row = Rows.FirstOrDefault(r =>
            r.TryGetValue("scenarioType", out var val) &&
            val?.Trim().ToLowerInvariant() == normalized
        );

        if (row == null)
            throw new InvalidOperationException(
                $"No CSV row for scenarioType='{scenarioType}' (normalized='{normalized}')"
            );

        return row;
    }
}
