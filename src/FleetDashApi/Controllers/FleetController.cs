using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleetDashApi.Data;
using FleetDashApi.Models;

namespace FleetDashApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FleetController : ControllerBase
{
    private readonly FleetDbContext _context;

    public FleetController(FleetDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vehicles = await _context.FleetVehicles.ToListAsync();
        return Ok(vehicles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var vehicle = await _context.FleetVehicles.FindAsync(id);

        if (vehicle == null)
            return NotFound();

        return Ok(vehicle);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Vehicle vehicle)
    {
        if (string.IsNullOrEmpty(vehicle.Id))
        {
            vehicle.Id = $"VAN-{Guid.NewGuid().ToString("N")[..8]}";
        }

        vehicle.LastUpdated = DateTime.UtcNow;

        _context.FleetVehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = vehicle.Id },
            vehicle
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] Vehicle updated)
    {
        var existing = await _context.FleetVehicles.FindAsync(id);

        if (existing == null)
            return NotFound();

        existing.PassengerCapacity = updated.PassengerCapacity;
        existing.Status = updated.Status;
        existing.AssignedDriverId = updated.AssignedDriverId;
        existing.CurrentTripId = updated.CurrentTripId;
        existing.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var vehicle = await _context.FleetVehicles.FindAsync(id);

        if (vehicle == null)
            return NotFound();

        _context.FleetVehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            vehicleCount = _context.FleetVehicles.Count()
        });
    }
}
