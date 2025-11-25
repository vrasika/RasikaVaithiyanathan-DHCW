using QuoteAutomationFramework.Utilities;

public static class Logger
{
    private static readonly object _lockObj = new();
    private static readonly string LogDirectory;
    private static readonly string LogFilePath;

    static Logger()
    {
        var projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)
                                   ?.Parent?.Parent?.Parent?.FullName
                             ?? AppDomain.CurrentDomain.BaseDirectory;

        var logDir = ConfigReader.GetValue("Logging:LogDirectory") ?? "Logs";
        LogDirectory = Path.Combine(projectRoot, logDir);
        Directory.CreateDirectory(LogDirectory);

        var logFile = ConfigReader.GetValue("Logging:LogFileName")
                      ?? $"automation_{DateTime.Now:yyyyMMdd_HHmmss}.log";

        LogFilePath = Path.Combine(LogDirectory, logFile);
    }

    private static void Write(string level, string message, Exception? ex = null)
    {
        lock (_lockObj)
        {
            try
            {
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
                if (ex != null) line += Environment.NewLine + ex;
                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
            catch { }
        }
    }

    public static void Debug(string msg) => Write("DEBUG", msg);
    public static void Info(string msg) => Write("INFO", msg);
    public static void Error(string msg, Exception? ex = null) => Write("ERROR", msg, ex);
    public static void Step(string msg) => Write("STEP", msg);
}
