using FlightReservationSystem.Business.DTOs.AirportDto;
using FlightReservationSystem.Business.Services.Interfaces;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class AirportMenu : MenuBase
{
    private readonly IAirportService _airport;

    public AirportMenu(IAirportService airport)
    {
        _airport = airport;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Airport Management");
            MenuOptions("Add airport", "Update airport", "Remove airport", "List airports", "Find airport by ID", "Find airport by code", "Search airports", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1": ConsoleHelpers.Print(await _airport.AddAirportAsync(ConsoleHelpers.ReadDto<CreateAirportDto>("Add Airport"))); break;
                case "2": ConsoleHelpers.Print(await _airport.UpdateAirportAsync(ConsoleHelpers.ReadInt("Airport ID"), ConsoleHelpers.ReadDto<UpdateAirportDto>("Update Airport"))); break;
                case "3":
                    if (ConsoleHelpers.Confirm("Remove this airport?")) { await _airport.RemoveAirportAsync(ConsoleHelpers.ReadInt("Airport ID")); Console.WriteLine("Airport removed."); }
                    break;
                case "4": ConsoleHelpers.Print(await _airport.GetAllAirportsAsync()); break;
                case "5": ConsoleHelpers.Print(await _airport.GetAirportByIdAsync(ConsoleHelpers.ReadInt("Airport ID"))); break;
                case "6": ConsoleHelpers.Print(await _airport.GetAirportByCodeAsync(ConsoleHelpers.ReadRequired("Airport code"))); break;
                case "7": ConsoleHelpers.Print(await _airport.SearchAirportsAsync(ConsoleHelpers.ReadRequired("Search term"))); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}