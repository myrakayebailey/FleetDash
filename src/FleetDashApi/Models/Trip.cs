namespace FleetDashApi.Models;

public class Trip
{
    public string Id { get; set; } = string.Empty;

    public string ReservationId { get; set; } = string.Empty;

    public string VehicleId { get; set; } = string.Empty;

    public string DriverId { get; set; } = string.Empty;

    public string PickupLocation { get; set; } = string.Empty;

    public string DropoffLocation { get; set; } = string.Empty;

    public DateTime ScheduledStart { get; set; }

    public DateTime EstimatedEnd { get; set; }

    public int EstimatedDrivingMinutes { get; set; }

    public TripStatus Status { get; set; } = TripStatus.Scheduled;

    public Vehicle? Vehicle { get; set; }

    public Driver? Driver { get; set; }
}

public enum TripStatus
{
    Scheduled,
    InProgress,
    Completed,
    Cancelled
}