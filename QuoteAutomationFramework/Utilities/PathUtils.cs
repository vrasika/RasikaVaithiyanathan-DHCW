using System;
using System.IO;

namespace QuoteAutomationFramework.Utilities
{
    public static class PathUtils
    {
        public static string ResolveProjectRelativePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                throw new ArgumentException("Relative path for attachment is empty.", nameof(relativePath));

            // Go from bin/Debug/net6.0 back to project root
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var projectDir = Directory.GetParent(baseDir)      // net6.0
                              ?.Parent                         // Debug
                              ?.Parent                         // bin
                              ?.Parent                         // project folder
                              ?.FullName;

            if (string.IsNullOrEmpty(projectDir))
                throw new DirectoryNotFoundException("Could not determine project directory from base path: " + baseDir);

            // Normalize separators and combine
            var normalized = relativePath.Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(projectDir, normalized);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Attachment not found at: {fullPath}");

            return fullPath;
        }
    }
}
