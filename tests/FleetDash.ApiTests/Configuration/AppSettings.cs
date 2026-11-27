// ================================================================
// NAMESPACE: Organizes our test configuration code
// ================================================================
namespace FleetDash.ApiTests.Configuration
{
    /// <summary>
    /// Configuration settings for the test project.
    /// </summary>
    public class AppSettings
    {
        /// <summary>Which environment we're testing</summary>
        public string Environment { get; set; } = "dev";

        /// <summary>Base URL of the API we're testing</summary>
        public string ApiBaseUrl { get; set; } = "http://localhost:5068";
    }
}