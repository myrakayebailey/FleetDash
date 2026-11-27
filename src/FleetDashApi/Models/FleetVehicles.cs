namespace FleetDashApi.Models
{
    /// <summary>
    /// Represents a single vehicle in the fleet.
    /// This is the MODEL - it defines what a "vehicle" looks like in our system.
    /// 
    /// This maps to a row in the FleetVehicles table in the database.
    /// Each property becomes a column.
    /// </summary>
    public class FleetVehicle
    {
        // Unique identifier like "TRK-1001"
        public string Id { get; set; } = string.Empty;

        // Destination city (Chicago, St. Louis, etc.)
        public string Destination { get; set; } = string.Empty;

        // Route/highway name (I-55 North, etc.)
        public string Route { get; set; } = string.Empty;

        // Current status: in-transit, idle, maintenance
        public string Status { get; set; } = string.Empty;

        // Position on the map (latitude percentage for visualization)
        public double Latitude { get; set; }

        // Position on the map (longitude percentage for visualization)
        public double Longitude { get; set; }

        // Name of the driver assigned to this vehicle (nullable)
        public string? DriverName { get; set; }

        // Date of last maintenance (nullable)
        public DateTime? LastMaintenance { get; set; }

        // Fuel level as percentage (0-100)
        public int FuelLevel { get; set; } = 100;

        // When was this record last updated? Auto-set to UTC time
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}