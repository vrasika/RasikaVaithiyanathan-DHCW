using System;
using System.Collections.Generic;
using System.IO;

namespace QuoteAutomationFramework.Utilities
{
    public static class TextFileStore
    {
        public static void AppendSubmittedApplication(Dictionary<string, string> values)
        {
            try
            {
                // FORCE path to use project folder, not bin/
                var projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;

                var submittedPath = Path.Combine(projectDir,
                    ConfigReader.GetValue("TestData:SubmittedApplicationsPath")
                    ?? "TestData/SubmittedApplications.txt");

                Directory.CreateDirectory(Path.GetDirectoryName(submittedPath)!);

                using var sw = new StreamWriter(submittedPath, append: true);
                sw.WriteLine("===== Submitted Application =====");
                sw.WriteLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sw.WriteLine("Submitted Values:");

                foreach (var kvp in values)
                    sw.WriteLine($"{kvp.Key}: {kvp.Value}");

                sw.WriteLine("----------------------------------------");
            }
            catch (Exception ex)
            {
                Logger.Error("Error writing submitted application", ex);
            }
        }

    }
}
