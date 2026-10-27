using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.DataAccess.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Flight> Flights => Set<Flight>();
    public DbSet<Passenger> Passengers => Set<Passenger>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<FlightPriceRule> FlightPriceRules => Set<FlightPriceRule>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

//OnModelCreating to configure how our entities map to the database, and ApplyConfigurationsFromAssembly automatically finds and applies their configuration classes.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}