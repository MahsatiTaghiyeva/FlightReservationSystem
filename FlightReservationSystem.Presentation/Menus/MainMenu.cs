namespace FlightReservationSystem.Presentation.Menus;

public sealed class MainMenu : MenuBase
{
    private readonly AircraftMenu _aircraftMenu;
    private readonly AirportMenu _airportMenu;
    private readonly FlightMenu _flightMenu;
    private readonly PassengerMenu _passengerMenu;
    private readonly ReservationMenu _reservationMenu;
    private readonly TicketMenu _ticketMenu;
    private readonly FlightPriceRuleMenu _priceRuleMenu;
    private readonly ReportsMenu _reportsMenu;

    public MainMenu(
        AircraftMenu aircraftMenu,
        AirportMenu airportMenu,
        FlightMenu flightMenu,
        PassengerMenu passengerMenu,
        ReservationMenu reservationMenu,
        TicketMenu ticketMenu,
        FlightPriceRuleMenu priceRuleMenu,
        ReportsMenu reportsMenu)
    {
        _aircraftMenu = aircraftMenu;
        _airportMenu = airportMenu;
        _flightMenu = flightMenu;
        _passengerMenu = passengerMenu;
        _reservationMenu = reservationMenu;
        _ticketMenu = ticketMenu;
        _priceRuleMenu = priceRuleMenu;
        _reportsMenu = reportsMenu;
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
                    case "1": await _aircraftMenu.RunAsync(); break;
                    case "2": await _airportMenu.RunAsync(); break;
                    case "3": await _flightMenu.RunAsync(); break;
                    case "4": await _passengerMenu.RunAsync(); break;
                    case "5": await _reservationMenu.RunAsync(); break;
                    case "6": await _ticketMenu.RunAsync(); break;
                    case "7": await _priceRuleMenu.RunAsync(); break;
                    case "8": await _reportsMenu.RunAsync(); break;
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
}