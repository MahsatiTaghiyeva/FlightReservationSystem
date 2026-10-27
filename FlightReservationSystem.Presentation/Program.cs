using FlightReservationSystem.Business.Mapping;
using FlightReservationSystem.Business.Services.Implementations;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Context;
using FlightReservationSystem.DataAccess.Repositories.Implementations;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Presentation.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Hide routine EF Core SQL command logs while keeping warnings and errors.
builder.Logging.AddFilter(
    "Microsoft.EntityFrameworkCore.Database.Command",
    LogLevel.Warning);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found in appsettings.json.");
}

// Connecting Entity Framework Core to the database
builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseSqlServer(connectionString)
        .ConfigureWarnings(warnings =>
            warnings.Ignore(
                Microsoft.EntityFrameworkCore.Diagnostics
                    .CoreEventId.NavigationBaseIncludeIgnored)));
// Register your generic repository.
builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingProfile).Assembly);

// Tell Dependency Injection which implementation to provide for each service interface.
builder.Services.AddScoped<IAircraftService, AircraftService>();
builder.Services.AddScoped<IAirportService, AirportService>();
builder.Services.AddScoped<IFlightService, FlightService>();
builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IFlightPriceRuleService, FlightPriceRuleService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddTransient<AircraftMenu>();
builder.Services.AddTransient<AirportMenu>();
builder.Services.AddTransient<FlightMenu>();
builder.Services.AddTransient<PassengerMenu>();
builder.Services.AddTransient<ReservationMenu>();
builder.Services.AddTransient<TicketMenu>();
builder.Services.AddTransient<FlightPriceRuleMenu>();
builder.Services.AddTransient<ReportsMenu>();
builder.Services.AddTransient<MainMenu>();
using var host = builder.Build(); // Building and starting the application

try
{
    await using var scope = host.Services.CreateAsyncScope();

    var menu = scope.ServiceProvider.GetRequiredService<MainMenu>();
    await menu.RunAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Application error: {ex.Message}");
    Console.WriteLine(
        "Check your connection string, database availability, and service registrations.");
}