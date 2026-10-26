using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class ReservationMenu : MenuBase
{
    private readonly IReservationService _reservation;

    public ReservationMenu(IReservationService reservation)
    {
        _reservation = reservation;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Reservation Management");
            MenuOptions("Create reservation", "Confirm reservation", "Cancel reservation", "List reservations", "Find reservation by ID", "Find reservation by code", "Reservations by flight", "Reservations by passenger", "Reservations by status", "Reservations by date interval", "Expire reservation", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1":
                {
                    var dto = new CreateReservationDto
                    {
                        PassengerId = ConsoleHelpers.ReadInt("Passenger ID"),
                        FlightId = ConsoleHelpers.ReadInt("Flight ID")
                    };
                    var count = ReadPositiveInt("Number of tickets");
                    for (var i = 1; i <= count; i++)
                    {
                        Console.WriteLine($"Ticket {i}");
                        dto.Tickets.Add(new TicketResponseDto
                        {
                            SeatNumber = ConsoleHelpers.ReadRequired("Seat number"),
                            ClassType = ConsoleHelpers.ReadEnum<ClassType>("Class")
                        });
                    }
                    ConsoleHelpers.Print(await _reservation.CreateReservationAsync(dto));
                    break;
                }
                case "2": ConsoleHelpers.Print(await _reservation.ConfirmReservationAsync(ConsoleHelpers.ReadInt("Reservation ID"))); break;
                case "3": await _reservation.CancelReservationAsync(ConsoleHelpers.ReadInt("Reservation ID")); Console.WriteLine("Reservation cancelled."); break;
                case "4": ConsoleHelpers.Print(await _reservation.GetAllReservationsAsync()); break;
                case "5": ConsoleHelpers.Print(await _reservation.GetReservationByIdAsync(ConsoleHelpers.ReadInt("Reservation ID"))); break;
                case "6": ConsoleHelpers.Print(await _reservation.GetReservationByCodeAsync(ConsoleHelpers.ReadRequired("Reservation code"))); break;
                case "7": ConsoleHelpers.Print(await _reservation.GetReservationsByFlightIdAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "8": ConsoleHelpers.Print(await _reservation.GetReservationsByPassengerIdAsync(ConsoleHelpers.ReadInt("Passenger ID"))); break;
                case "9": ConsoleHelpers.Print(await _reservation.GetReservationsByStatusAsync(ConsoleHelpers.ReadEnum<ReservationStatus>("Status"))); break;
                case "10":
                {
                    var start = ConsoleHelpers.ReadDateTime("Start date");
                    var end = ConsoleHelpers.ReadDateTime("End date");
                    if (end < start) throw new ArgumentException("End date must be after start date.");
                    ConsoleHelpers.Print(await _reservation.GetReservationsByDateIntervalAsync(start, end));
                    break;
                }
                case "11": await _reservation.ExpireReservationAsync(ConsoleHelpers.ReadInt("Reservation ID")); Console.WriteLine("Reservation expired."); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }
}