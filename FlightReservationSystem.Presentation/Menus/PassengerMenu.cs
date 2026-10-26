using FlightReservationSystem.Business.DTOs.PassengerDto;
using FlightReservationSystem.Business.Services.Interfaces;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class PassengerMenu : MenuBase
{
    private readonly IPassengerService _passenger;

    public PassengerMenu(IPassengerService passenger)
    {
        _passenger = passenger;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Passenger Management");
            MenuOptions("Add passenger", "Update passenger", "Remove passenger", "List passengers", "Find passenger by ID", "Find passenger by passport", "Search passengers", "Passenger reservations", "Passenger tickets", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1": ConsoleHelpers.Print(await _passenger.AddPassengerAsync(ConsoleHelpers.ReadDto<CreatePassengerDto>("Add Passenger"))); break;
                case "2": ConsoleHelpers.Print(await _passenger.UpdatePassengerAsync(ConsoleHelpers.ReadInt("Passenger ID"), ConsoleHelpers.ReadDto<UpdatePassengerDto>("Update Passenger"))); break;
                case "3":
                    if (ConsoleHelpers.Confirm("Remove this passenger?")) { await _passenger.RemovePassengerAsync(ConsoleHelpers.ReadInt("Passenger ID")); Console.WriteLine("Passenger removed."); }
                    break;
                case "4": ConsoleHelpers.Print(await _passenger.GetAllPassengersAsync()); break;
                case "5": ConsoleHelpers.Print(await _passenger.GetPassengerByIdAsync(ConsoleHelpers.ReadInt("Passenger ID"))); break;
                case "6": ConsoleHelpers.Print(await _passenger.GetPassengerByPassportNumberAsync(ConsoleHelpers.ReadRequired("Passport number"))); break;
                case "7": ConsoleHelpers.Print(await _passenger.SearchPassengersAsync(ConsoleHelpers.ReadRequired("Search term"))); break;
                case "8": ConsoleHelpers.Print(await _passenger.GetPassengerReservationsAsync(ConsoleHelpers.ReadInt("Passenger ID"))); break;
                case "9": ConsoleHelpers.Print(await _passenger.GetPassengerTicketsAsync(ConsoleHelpers.ReadInt("Passenger ID"))); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}