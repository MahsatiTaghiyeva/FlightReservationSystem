using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.DTOs.AirportDto;
using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;
using FlightReservationSystem.Business.DTOs.PassengerDto;
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class MainMenu
{
    private readonly IAircraftService _aircraft;
    private readonly IAirportService _airport;
    private readonly IFlightService _flight;
    private readonly IPassengerService _passenger;
    private readonly IReservationService _reservation;
    private readonly ITicketService _ticket;
    private readonly IFlightPriceRuleService _priceRule;
    private readonly IReportService _report;

    public MainMenu(IAircraftService aircraft, IAirportService airport,
        IFlightService flight, IPassengerService passenger,
        IReservationService reservation, ITicketService ticket,
        IFlightPriceRuleService priceRule, IReportService report)
    {
        _aircraft = aircraft;
        _airport = airport;
        _flight = flight;
        _passenger = passenger;
        _reservation = reservation;
        _ticket = ticket;
        _priceRule = priceRule;
        _report = report;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Flight Reservation System");
            Console.WriteLine("1. Aircraft Management");
            Console.WriteLine("2. Airport Management");
            Console.WriteLine("3. Flight Management");
            Console.WriteLine("4. Passenger Management");
            Console.WriteLine("5. Reservation Management");
            Console.WriteLine("6. Ticket Management");
            Console.WriteLine("7. Flight Price Rule Management");
            Console.WriteLine("8. Reports");
            Console.WriteLine("0. Exit");
            var choice = ConsoleHelpers.ReadRequired("Choice");
            try
            {
                switch (choice)
                {
                    case "1": await AircraftMenuAsync(); break;
                    case "2": await AirportMenuAsync(); break;
                    case "3": await FlightMenuAsync(); break;
                    case "4": await PassengerMenuAsync(); break;
                    case "5": await ReservationMenuAsync(); break;
                    case "6": await TicketMenuAsync(); break;
                    case "7": await PriceRuleMenuAsync(); break;
                    case "8": await ReportsMenuAsync(); break;
                    case "0": return;
                    default: InvalidChoice(); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
                ConsoleHelpers.Pause();
            }
        }
    }

    private async Task AircraftMenuAsync()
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

    private async Task AirportMenuAsync()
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

    private async Task FlightMenuAsync()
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

    private async Task PassengerMenuAsync()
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

    private async Task ReservationMenuAsync()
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

    private async Task TicketMenuAsync()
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

    private async Task PriceRuleMenuAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Flight Price Rule Management");
            MenuOptions("Add price rule", "Update price rule", "Remove price rule", "List price rules", "Rules by flight", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1": ConsoleHelpers.Print(await _priceRule.AddFlightPriceRuleAsync(ConsoleHelpers.ReadDto<CreateFlightPriceRuleDto>("Add Price Rule"))); break;
                case "2": ConsoleHelpers.Print(await _priceRule.UpdateFlightPriceRuleAsync(ConsoleHelpers.ReadInt("Rule ID"), ConsoleHelpers.ReadDto<UpdateFlightPriceRuleDto>("Update Price Rule"))); break;
                case "3":
                    if (ConsoleHelpers.Confirm("Remove this price rule?")) { await _priceRule.RemoveFlightPriceRuleAsync(ConsoleHelpers.ReadInt("Rule ID")); Console.WriteLine("Price rule removed."); }
                    break;
                case "4": ConsoleHelpers.Print(await _priceRule.GetAllFlightPriceRulesAsync()); break;
                case "5": ConsoleHelpers.Print(await _priceRule.GetFlightPriceRulesByFlightIdAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }

    private async Task ReportsMenuAsync()
    {
        while (true)
        {
            ConsoleHelpers.Header("Reports");
            MenuOptions("Calculate ticket price", "Apply discount", "Flight revenue report", "Total revenue", "Available seats by class", "Sold tickets by flight", "Back");
            switch (ConsoleHelpers.ReadRequired("Choice"))
            {
                case "1":
                    Console.WriteLine($"Ticket price: {await _report.CalculateTicketPriceAsync(ConsoleHelpers.ReadInt("Flight ID"), ConsoleHelpers.ReadEnum<ClassType>("Class")):0.00}");
                    break;
                case "2":
                    Console.WriteLine($"Final price: {await _report.ApplyDiscountAsync(ConsoleHelpers.ReadDecimal("Base price"), ConsoleHelpers.ReadDecimal("Discount percentage")):0.00}");
                    break;
                case "3": ConsoleHelpers.Print(await _report.GetFlightRevenueAsync(ConsoleHelpers.ReadInt("Flight ID"))); break;
                case "4": Console.WriteLine($"Total revenue: {await _report.GetTotalRevenueAsync():0.00}"); break;
                case "5": Console.WriteLine($"Available seats: {await _report.GetAvailableSeatCountAsync(ConsoleHelpers.ReadInt("Flight ID"), ConsoleHelpers.ReadEnum<ClassType>("Class"))}"); break;
                case "6": Console.WriteLine($"Sold tickets: {await _report.GetSoldTicketCountAsync(ConsoleHelpers.ReadInt("Flight ID"))}"); break;
                case "0": return;
                default: InvalidChoice(); continue;
            }
            ConsoleHelpers.Pause();
        }
    }

    private static void MenuOptions(params string[] options)
    {
        for (var i = 0; i < options.Length - 1; i++)
            Console.WriteLine($"{i + 1}. {options[i]}");
        Console.WriteLine("0. " + options[^1]);
    }

    private static int ReadPositiveInt(string label)
    {
        while (true)
        {
            var value = ConsoleHelpers.ReadInt(label);
            if (value > 0) return value;
            Console.WriteLine("Enter a number greater than zero.");
        }
    }

    private static void InvalidChoice() => Console.WriteLine("Invalid choice. Please try again.");
}
