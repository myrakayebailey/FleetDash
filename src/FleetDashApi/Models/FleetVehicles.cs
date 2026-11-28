namespace FleetDashApi.Models;

public class Vehicle
{
    public string Id { get; set; } = string.Empty;

    public int PassengerCapacity { get; set; }

    public VehicleStatus Status { get; set; } = VehicleStatus.Active;

    // The driver's regular vehicle assignment.
    public string? AssignedDriverId { get; set; }

    // The trip currently being handled, if any.
    public string? CurrentTripId { get; set; }

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}

public enum VehicleStatus
{
    Active,
    OutOfService,
    Maintenance
}