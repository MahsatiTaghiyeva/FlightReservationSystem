using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class FlightMenu : MenuBase
{
    private readonly IFlightService _flight;

    public FlightMenu(IFlightService flight)
    {
        _flight = flight;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Flight Management");
            MenuOptions("Create flight", "Update flight", "Cancel flight", "List flights", "Find flight by ID", "Find flight by number", "Search flights", "Flights by date interval", "Flights by status", "Available flights", "Available seats by class", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1": ConsoleHelpers.Print(await _flight.CreateFlightAsync(ConsoleHelpers.ReadDto<CreateFlightDto>("Create Flight"))); break;
                case "2": ConsoleHelpers.Print(await _flight.UpdateFlightAsync(ConsoleHelpers.ReadInt("Flight ID"), ConsoleHelpers.ReadDto<UpdateFlightDto>("Update Flight"))); break;
                case "3":
                    if (ConsoleHelpers.Confirm("Cancel this flight?")) { await _flight.CancelFlightAsync(ConsoleHelpers.ReadInt("Flight ID")); Console.WriteLine("Flight cancelled."); }
                    break;
                case "4": ConsoleHelpers.Print(await _flight.GetAllFlightsAsync()); break;
                case "5": ConsoleHelpers.Print(await _flight.GetFlightByIdAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "6": ConsoleHelpers.Print(await _flight.GetFlightByNumberAsync(ConsoleHelpers.ReadRequired("Flight number"))); break;
                case "7": ConsoleHelpers.Print(await _flight.SearchFlightsAsync(ConsoleHelpers.ReadDto<FlightSearchDto>("Search Flights"))); break;
                case "8":
                {
                    var start = ConsoleHelpers.ReadDateTime("Start date");
                    var end = ConsoleHelpers.ReadDateTime("End date");
                    if (end < start) throw new ArgumentException("End date must be after start date.");
                    ConsoleHelpers.Print(await _flight.GetFlightsByDateIntervalAsync(start, end));
                    break;
                }
                case "9": ConsoleHelpers.Print(await _flight.GetFlightsByStatusAsync(ConsoleHelpers.ReadEnum<FlightStatus>("Flight status"))); break;
                case "10": ConsoleHelpers.Print(await _flight.GetAvailableFlightsAsync()); break;
                case "11":
                {
                    var id = ConsoleHelpers.ReadInt("Flight ID");
                    var cls = ConsoleHelpers.ReadEnum<ClassType>("Class");
                    Console.WriteLine($"Available seats: {await _flight.GetAvailableSeatsAsync(id, cls)}");
                    break;
                }
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}