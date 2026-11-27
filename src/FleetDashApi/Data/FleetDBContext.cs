
using Microsoft.EntityFrameworkCore;
using FleetDashApi.Models;

namespace FleetDashApi.Data
{
    /// <summary>
    /// Database Context = the bridge between our C# code and the database.
    /// Entity Framework Core uses this to:
    /// 1. Create the database tables
    /// 2. Query data
    /// 3. Save changes
    /// 
    /// This is the "D" in ORM (Object-Relational Mapping).
    /// We work with C# objects, EF Core translates to SQL behind the scenes.
    /// </summary>
    public class FleetDbContext : DbContext
    {
        /// <summary>
        /// Constructor receives DbContextOptions from the DI container.
        /// These options tell EF Core which database to use (SQLite, PostgreSQL, etc.)
        /// </summary>
        public FleetDbContext(DbContextOptions<FleetDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet<T> = a collection of entities in the database.
        /// This becomes the "FleetVehicles" table.
        /// We can query this like a list: dbContext.FleetVehicles.ToList()
        /// </summary>
        public DbSet<FleetVehicle> FleetVehicles { get; set; }

        /// <summary>
        /// Configure the model before it's applied to the database.
        /// Here we seed initial data so we have something to work with.
        /// 
        /// OnModelCreating is called by EF Core when it builds the model.
        /// We use it to:
        /// 1. Set up relationships (not needed here)
        /// 2. Seed data (what we're doing)
        /// 3. Configure indexes, keys, etc.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed initial data: 8 trucks with realistic logistics data
            // This runs the first time the database is created.
            // If the table already has data, this doesn't run again.
            modelBuilder.Entity<FleetVehicle>().HasData(
                new FleetVehicle { Id = "TRK-1001", Destination = "Chicago", Route = "I-55 North", Status = "in-transit", Latitude = 42, Longitude = 38, DriverName = "John Smith", FuelLevel = 75 },
                new FleetVehicle { Id = "TRK-1002", Destination = "St. Louis", Route = "I-55 North", Status = "idle", Latitude = 58, Longitude = 45, DriverName = "Maria Garcia", FuelLevel = 90 },
                new FleetVehicle { Id = "TRK-1003", Destination = "Memphis", Route = "I-70 West", Status = "maintenance", Latitude = 30, Longitude = 60, DriverName = "James Brown", FuelLevel = 100 },
                new FleetVehicle { Id = "TRK-1004", Destination = "Chicago", Route = "I-90 East", Status = "in-transit", Latitude = 70, Longitude = 25, DriverName = "Sarah Johnson", FuelLevel = 65 },
                new FleetVehicle { Id = "TRK-1005", Destination = "St. Louis", Route = "I-90 East", Status = "idle", Latitude = 50, Longitude = 70, DriverName = "Robert Chen", FuelLevel = 85 },
                new FleetVehicle { Id = "TRK-1006", Destination = "Memphis", Route = "I-70 West", Status = "in-transit", Latitude = 25, Longitude = 80, DriverName = "Emily Wilson", FuelLevel = 55 },
                new FleetVehicle { Id = "TRK-1007", Destination = "Chicago", Route = "I-55 North", Status = "maintenance", Latitude = 80, Longitude = 55, DriverName = "David Park", FuelLevel = 100 },
                new FleetVehicle { Id = "TRK-1008", Destination = "St. Louis", Route = "I-70 West", Status = "idle", Latitude = 15, Longitude = 20, DriverName = "Lisa Rodriguez", FuelLevel = 95 }
            );
        }
    }
}