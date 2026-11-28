namespace FleetDashApi.Models;

public class Reservation
{
    public string Id { get; set; } = string.Empty;

    public string PassengerName { get; set; } = string.Empty;

    public string PassengerPhone { get; set; } = string.Empty;

    public string PickupLocation { get; set; } = string.Empty;

    public string DropoffLocation { get; set; } = string.Empty;

    public DateTime RequestedPickupTime { get; set; }

    public int PassengerCount { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Trip? Trip { get; set; }
}

public enum ReservationStatus
{
    Pending,
    Approved,
    Rejected
}