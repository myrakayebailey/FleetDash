using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace FleetDash.ApiTests.Configuration
{
    /// <summary>
    /// Loads test configuration from appsettings.json and environment variables.
    /// </summary>
    public static class ConfigurationLoader
    {
        public static AppSettings Load()
        {
            // Determine environment from environment variable or default to "dev"
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "dev";

            Console.WriteLine($"📁 Loading test configuration for: {environment}");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var settings = new AppSettings();
            configuration.Bind(settings);
            settings.Environment = environment;

            return settings;
        }
    }
}