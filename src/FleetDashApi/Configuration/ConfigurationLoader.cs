using Microsoft.Extensions.Configuration;

namespace FleetDashApi.Configuration
{
    public static class ConfigurationLoader
    {
        public static AppSettings Load(string? environment = null)
        {
            var env = environment ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "dev";

            Console.WriteLine($"📁 Loading configuration for: {env}");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{env}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var settings = new AppSettings();
            configuration.Bind(settings);
            settings.Environment = env;

            return settings;
        }
    }
}