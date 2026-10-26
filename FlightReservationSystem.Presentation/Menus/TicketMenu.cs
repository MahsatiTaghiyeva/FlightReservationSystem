using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class TicketMenu : MenuBase
{
    private readonly ITicketService _ticket;

    public TicketMenu(ITicketService ticket)
    {
        _ticket = ticket;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Ticket Management");
            MenuOptions("Book ticket", "Cancel ticket", "List tickets", "Find ticket by ID", "Tickets by reservation", "Tickets by flight", "Tickets by status", "Validate seat availability", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1":
                {
                    var reservationId = ConsoleHelpers.ReadInt("Reservation ID");
                    var seat = ConsoleHelpers.ReadRequired("Seat number");
                    var cls = ConsoleHelpers.ReadEnum<ClassType>("Class");
                    ConsoleHelpers.Print(await _ticket.BookTicketAsync(reservationId, seat, cls));
                    break;
                }
                case "2": await _ticket.CancelTicketAsync(ConsoleHelpers.ReadInt("Ticket ID")); Console.WriteLine("Ticket cancelled."); break;
                case "3": ConsoleHelpers.Print(await _ticket.GetAllTicketsAsync()); break;
                case "4": ConsoleHelpers.Print(await _ticket.GetTicketByIdAsync(ConsoleHelpers.ReadInt("Ticket ID"))); break;
                case "5": ConsoleHelpers.Print(await _ticket.GetTicketsByReservationIdAsync(ConsoleHelpers.ReadInt("Reservation ID"))); break;
                case "6": ConsoleHelpers.Print(await _ticket.GetTicketsByFlightIdAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "7": ConsoleHelpers.Print(await _ticket.GetTicketsByStatusAsync(ConsoleHelpers.ReadEnum<TicketStatus>("Ticket status"))); break;
                case "8":
                {
                    var flightId = ConsoleHelpers.ReadInt("Flight ID");
                    var seat = ConsoleHelpers.ReadRequired("Seat number");
                    Console.WriteLine(await _ticket.ValidateSeatAvailabilityAsync(flightId, seat) ? "Seat is available." : "Seat is not available.");
                    break;
                }
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}