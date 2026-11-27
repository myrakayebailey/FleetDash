using RestSharp;
using System.Diagnostics;
using FleetDash.ApiTests.Configuration;
using FleetDash.ApiTests.Models;

namespace FleetDash.ApiTests.Helpers
{
    /// <summary>
    /// Helper class for making API calls to the FleetDash API.
    /// This wraps RestSharp to provide a clean interface for tests.
    /// </summary>
    public class ApiClient
    {
        private static readonly object StartupLock = new();
        private static bool _apiStarted;

        private readonly RestClient _client;
        private readonly AppSettings _settings;

        public ApiClient()
        {
            // Load configuration
            _settings = ConfigurationLoader.Load();
            EnsureApiIsRunning();

            // Configure RestSharp client
            var options = new RestClientOptions(_settings.ApiBaseUrl)
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            _client = new RestClient(options);
        }

        private static void EnsureApiIsRunning()
        {
            lock (StartupLock)
            {
                if (_apiStarted)
                {
                    return;
                }

                _apiStarted = true;
            }

            if (IsApiAvailable("http://localhost:5068"))
            {
                return;
            }

            var projectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/FleetDashApi/FleetDashApi.csproj"));
            if (!File.Exists(projectPath))
            {
                throw new FileNotFoundException($"Could not locate API project at '{projectPath}'.");
            }

            var processInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"run --project \"{projectPath}\" --urls http://localhost:5068",
                WorkingDirectory = Path.GetDirectoryName(projectPath)!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };

            processInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";

            using var process = Process.Start(processInfo)
                ?? throw new InvalidOperationException("Unable to start the FleetDash API process.");

            var timeout = DateTime.UtcNow.AddSeconds(30);
            while (DateTime.UtcNow < timeout)
            {
                if (IsApiAvailable("http://localhost:5068"))
                {
                    return;
                }

                if (process.HasExited)
                {
                    throw new InvalidOperationException("FleetDash API exited before it became healthy.");
                }

                Thread.Sleep(500);
            }

            throw new InvalidOperationException("FleetDash API did not start correctly within the timeout window.");
        }

        private static bool IsApiAvailable(string baseUrl)
        {
            try
            {
                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
                var response = client.GetAsync($"{baseUrl}/api/fleet/health").GetAwaiter().GetResult();
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets all vehicles from the fleet.
        /// </summary>
        public async Task<RestResponse<List<FleetVehicle>>> GetAllVehiclesAsync()
        {
            var request = new RestRequest("/api/fleet", Method.Get);
            return await _client.ExecuteAsync<List<FleetVehicle>>(request);
        }

        /// <summary>
        /// Gets a specific vehicle by ID.
        /// </summary>
        public async Task<RestResponse<FleetVehicle>> GetVehicleByIdAsync(string id)
        {
            var request = new RestRequest($"/api/fleet/{id}", Method.Get);
            return await _client.ExecuteAsync<FleetVehicle>(request);
        }

        /// <summary>
        /// Creates a new vehicle.
        /// </summary>
        public async Task<RestResponse<FleetVehicle>> CreateVehicleAsync(FleetVehicle vehicle)
        {
            var request = new RestRequest("/api/fleet", Method.Post);
            request.AddJsonBody(vehicle);
            return await _client.ExecuteAsync<FleetVehicle>(request);
        }

        /// <summary>
        /// Updates an existing vehicle.
        /// </summary>
        public async Task<RestResponse<FleetVehicle>> UpdateVehicleAsync(string id, FleetVehicle vehicle)
        {
            var request = new RestRequest($"/api/fleet/{id}", Method.Put);
            request.AddJsonBody(vehicle);
            return await _client.ExecuteAsync<FleetVehicle>(request);
        }

        /// <summary>
        /// Deletes a vehicle by ID.
        /// </summary>
        public async Task<RestResponse> DeleteVehicleAsync(string id)
        {
            var request = new RestRequest($"/api/fleet/{id}", Method.Delete);
            return await _client.ExecuteAsync(request);
        }

        /// <summary>
        /// Checks the health of the API.
        /// </summary>
        public async Task<RestResponse> HealthCheckAsync()
        {
            var request = new RestRequest("/api/fleet/health", Method.Get);
            return await _client.ExecuteAsync(request);
        }
    }
}