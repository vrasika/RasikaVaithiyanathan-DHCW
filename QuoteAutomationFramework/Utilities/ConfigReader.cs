using System;
using Microsoft.Extensions.Configuration;

namespace QuoteAutomationFramework.Utilities
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot _config;

        static ConfigReader()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var builder = new ConfigurationBuilder()
                .SetBasePath(baseDir)
                .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true);

            _config = builder.Build();
        }

        public static string? GetValue(string key)
        {
            try
            {
                var value = _config[key];
                Logger.Debug($"ConfigReader: {key} = {value}");
                return value;
            }
            catch (Exception ex)
            {
                Logger.Error($"Error reading config key {key}", ex);
                return null;
            }
        }
    }
}
