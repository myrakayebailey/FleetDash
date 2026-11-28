using Microsoft.EntityFrameworkCore;
using FleetDashApi.Models;

namespace FleetDashApi.Data;

public class FleetDbContext : DbContext
{
    public FleetDbContext(DbContextOptions<FleetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> FleetVehicles { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<DriverShift> DriverShifts { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Driver -> DriverShifts (one-to-many)
        modelBuilder.Entity<DriverShift>()
            .HasOne(shift => shift.Driver)
            .WithMany(driver => driver.Shifts)
            .HasForeignKey(shift => shift.DriverId)
            .OnDelete(DeleteBehavior.Cascade);

        // Vehicle -> Assigned Driver (many vehicles can reference a driver)
        modelBuilder.Entity<Vehicle>()
            .HasOne<Driver>()
            .WithOne()
            .HasForeignKey<Vehicle>(vehicle => vehicle.AssignedDriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Trip -> Vehicle
        modelBuilder.Entity<Trip>()
            .HasOne(trip => trip.Vehicle)
            .WithMany()
            .HasForeignKey(trip => trip.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Trip -> Driver
        modelBuilder.Entity<Trip>()
            .HasOne(trip => trip.Driver)
            .WithMany()
            .HasForeignKey(trip => trip.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reservation -> Trip (one-to-one)
        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Trip)
            .WithOne()
            .HasForeignKey<Trip>(trip => trip.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Vehicle -> Current Trip (optional one-to-one reference)
        modelBuilder.Entity<Vehicle>()
            .HasOne<Trip>()
            .WithOne()
            .HasForeignKey<Vehicle>(vehicle => vehicle.CurrentTripId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
