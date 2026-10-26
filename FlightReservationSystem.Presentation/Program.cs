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

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingProfile).Assembly);

builder.Services.AddScoped<IAircraftService, AircraftService>();
builder.Services.AddScoped<IAirportService, AirportService>();
builder.Services.AddScoped<IFlightService, FlightService>();
builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IFlightPriceRuleService, FlightPriceRuleService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddTransient<MainMenu>();

using var host = builder.Build();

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