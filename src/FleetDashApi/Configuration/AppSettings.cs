
namespace FleetDashApi.Configuration
{
    public class AppSettings
    {
        public string Environment { get; set; } = "dev";
        public string ApiBaseUrl { get; set; } = "http://localhost:5000";
        public DatabaseSettings Database { get; set; } = new();
        public AuthSettings Auth { get; set; } = new();
        public LoggingSettings Logging { get; set; } = new();
    }

    public class DatabaseSettings
    {
        public string ConnectionString { get; set; } = "Data Source=fleet.db";
        public string Provider { get; set; } = "SQLite";
        public int CommandTimeoutSeconds { get; set; } = 30;
    }

    public class AuthSettings
    {
        public string AdminUsername { get; set; } = "admin";
        public string AdminPassword { get; set; } = "fleet123";
    }

    public class LoggingSettings
    {
        public string Level { get; set; } = "Information";
        public bool EnableConsole { get; set; } = true;
        public bool EnableFile { get; set; } = false;
    }
}