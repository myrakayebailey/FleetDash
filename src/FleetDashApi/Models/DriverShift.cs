namespace FleetDashApi.Models;

public class DriverShift
{
    public int Id { get; set; }

    public string DriverId { get; set; } = string.Empty;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public Driver? Driver { get; set; }
}