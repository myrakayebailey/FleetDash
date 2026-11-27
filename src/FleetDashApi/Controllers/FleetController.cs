using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleetDashApi.Data;
using FleetDashApi.Models;

namespace FleetDashApi.Controllers
{
    /// <summary>
    /// API Controller for fleet operations.
    /// 
    /// [ApiController] = this is an API controller (not a view controller)
    /// [Route("api/[controller]")] = the URL will be /api/fleet
    /// 
    /// This controller handles:
    /// - GET /api/fleet → list all vehicles
    /// - GET /api/fleet/{id} → get one vehicle
    /// - POST /api/fleet → create a new vehicle
    /// - PUT /api/fleet/{id} → update a vehicle
    /// - DELETE /api/fleet/{id} → delete a vehicle
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FleetController : ControllerBase
    {
        // The database context - we use this to talk to the database
        private readonly FleetDbContext _context;

        /// <summary>
        /// Constructor - dependency injection gives us the database context.
        /// The DI container creates one of these and passes it to us.
        /// </summary>
        public FleetController(FleetDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET /api/fleet
        /// 
        /// Returns all vehicles in the fleet.
        /// This is the most common endpoint - the dashboard calls this to show the map.
        /// 
        /// async = this method runs asynchronously (doesn't block the thread)
        /// Task<IActionResult> = returns an HTTP response
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // ToListAsync() runs the SQL query and returns a list
            // EF Core translates this to: SELECT * FROM FleetVehicles
            var vehicles = await _context.FleetVehicles.ToListAsync();
            
            // Return 200 OK with the list of vehicles
            return Ok(vehicles);
        }

        /// <summary>
        /// GET /api/fleet/{id}
        /// 
        /// Returns a specific vehicle by ID.
        /// Example: /api/fleet/TRK-1001
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            // FindAsync tries to find a vehicle with the matching ID
            // Returns null if not found
            var vehicle = await _context.FleetVehicles.FindAsync(id);
            
            if (vehicle == null)
                return NotFound();  // 404 Not Found

            return Ok(vehicle);  // 200 OK with the vehicle data
        }

        /// <summary>
        /// POST /api/fleet
        /// 
        /// Creates a new vehicle.
        /// The client sends JSON in the request body, and we bind it to a FleetVehicle object.
        /// 
        /// [FromBody] = take the JSON from the request body and deserialize it.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FleetVehicle vehicle)
        {
            // If the client didn't provide an ID, generate one
            // This makes the API easier to use
            if (string.IsNullOrEmpty(vehicle.Id))
            {
                vehicle.Id = $"TRK-{new Random().Next(1000, 9999)}";
            }
            
            // Set the last updated time
            vehicle.LastUpdated = DateTime.UtcNow;

            // Add the vehicle to the database context (staged for insert)
            _context.FleetVehicles.Add(vehicle);
            
            // SaveChangesAsync() actually runs the INSERT SQL command
            await _context.SaveChangesAsync();
            
            // Return 201 Created with the location of the new resource
            // This follows REST best practices
            return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle);
        }

        /// <summary>
        /// PUT /api/fleet/{id}
        /// 
        /// Updates an existing vehicle.
        /// The client sends the full updated object.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] FleetVehicle updated)
        {
            // Find the existing vehicle
            var existing = await _context.FleetVehicles.FindAsync(id);
            if (existing == null)
                return NotFound();

            // Update all properties
            existing.Destination = updated.Destination;
            existing.Route = updated.Route;
            existing.Status = updated.Status;
            existing.Latitude = updated.Latitude;
            existing.Longitude = updated.Longitude;
            existing.DriverName = updated.DriverName;
            existing.FuelLevel = updated.FuelLevel;
            existing.LastUpdated = DateTime.UtcNow;

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Return 200 OK with the updated vehicle
            return Ok(existing);
        }

        /// <summary>
        /// DELETE /api/fleet/{id}
        /// 
        /// Deletes a vehicle from the fleet.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            // Find the vehicle
            var vehicle = await _context.FleetVehicles.FindAsync(id);
            if (vehicle == null)
                return NotFound();

            // Remove it from the database context
            _context.FleetVehicles.Remove(vehicle);
            
            // Save changes
            await _context.SaveChangesAsync();
            
            // Return 204 No Content (successful delete, nothing to return)
            return NoContent();
        }

        /// <summary>
        /// GET /api/fleet/health
        /// 
        /// Health check endpoint - useful for monitoring and CI/CD.
        /// Returns the current status and vehicle count.
        /// </summary>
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
}