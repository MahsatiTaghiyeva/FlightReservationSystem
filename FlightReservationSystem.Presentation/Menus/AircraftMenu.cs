using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class AircraftMenu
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

            MenuOptions(
                "Add aircraft",
                "Update aircraft",
                "Remove aircraft",
                "List aircraft",
                "Find aircraft by ID",
                "Filter by status",
                "View aircraft flights",
                "Back");

            try
            {
                switch (ConsoleHelpers.ReadRequired("Choice"))
                {
                    case "1":
                        ConsoleHelpers.Print(
                            await _aircraft.AddAircraft(
                                ConsoleHelpers.ReadDto<CreateAircraftDto>("Add Aircraft")));
                        break;

                    case "2":
                    {
                        var id = ConsoleHelpers.ReadInt("Aircraft ID");
                        var dto = ConsoleHelpers.ReadDto<UpdateAircraftDto>("Update Aircraft");

                        ConsoleHelpers.Print(
                            await _aircraft.UpdateAircraft(id, dto));
                        break;
                    }

                    case "3":
                    {
                        var id = ConsoleHelpers.ReadInt("Aircraft ID");

                        if (ConsoleHelpers.Confirm("Remove this aircraft?"))
                        {
                            await _aircraft.RemoveAircraft(id);
                            Console.WriteLine("Aircraft removed.");
                        }

                        break;
                    }

                    case "4":
                        ConsoleHelpers.Print(await _aircraft.GetAllAircrafts());
                        break;

                    case "5":
                        ConsoleHelpers.Print(
                            await _aircraft.GetAircraftById(
                                ConsoleHelpers.ReadInt("Aircraft ID")));
                        break;

                    case "6":
                        ConsoleHelpers.Print(
                            await _aircraft.GetAircraftsByStatus(
                                ConsoleHelpers.ReadEnum<AircraftStatus>("Status")));
                        break;

                    case "7":
                        ConsoleHelpers.Print(
                            await _aircraft.GetAircraftFlights(
                                ConsoleHelpers.ReadInt("Aircraft ID")));
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
            }

            ConsoleHelpers.Pause();
        }
    }

    private static void MenuOptions(params string[] options)
    {
        for (var i = 0; i < options.Length - 1; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }

        Console.WriteLine($"0. {options[^1]}");
    }
}