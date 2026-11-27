namespace FleetDash.ApiTests.Models
{
    /// <summary>
    /// Represents a vehicle in the fleet.
    /// This matches the model in the FleetDash API.
    /// </summary>
    public class FleetVehicle
    {
        public string Id { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? DriverName { get; set; }
        public DateTime? LastMaintenance { get; set; }
        public int FuelLevel { get; set; } = 100;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}