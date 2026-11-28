namespace FleetDashApi.Models;

public class Driver
{
    public string Id { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<DriverShift> Shifts { get; set; } = new List<DriverShift>();
}
