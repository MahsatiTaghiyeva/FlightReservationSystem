using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class AircraftMenu : MenuBase
{
    private readonly IAircraftService _aircraft;

    public AircraftMenu(IAircraftService aircraft)
    {
        _aircraft = aircraft;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Aircraft Management");
            MenuOptions("Add aircraft", "Update aircraft", "Remove aircraft", "List aircraft", "Find aircraft by ID", "Filter by status", "View aircraft flights", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1":
                    ConsoleHelpers.Print(await _aircraft.AddAircraft(ConsoleHelpers.ReadDto<CreateAircraftDto>("Add Aircraft")));
                    break;
                case "2":
                {
                    var id = ConsoleHelpers.ReadInt("Aircraft ID");
                    ConsoleHelpers.Print(await _aircraft.UpdateAircraft(id, ConsoleHelpers.ReadDto<UpdateAircraftDto>("Update Aircraft")));
                    break;
                }
                case "3":
                    if (ConsoleHelpers.Confirm("Remove this aircraft?")) { await _aircraft.RemoveAircraft(ConsoleHelpers.ReadInt("Aircraft ID")); Console.WriteLine("Aircraft removed."); }
                    break;
                case "4": ConsoleHelpers.Print(await _aircraft.GetAllAircrafts()); break;
                case "5": ConsoleHelpers.Print(await _aircraft.GetAircraftById(ConsoleHelpers.ReadInt("Aircraft ID"))); break;
                case "6": ConsoleHelpers.Print(await _aircraft.GetAircraftsByStatus(ConsoleHelpers.ReadEnum<AircraftStatus>("Status"))); break;
                case "7": ConsoleHelpers.Print(await _aircraft.GetAircraftFlights(ConsoleHelpers.ReadInt("Aircraft ID"))); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}