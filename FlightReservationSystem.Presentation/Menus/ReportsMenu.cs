using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Presentation.Menus;

public sealed class ReportsMenu : MenuBase
{
    private readonly IReportService _report;

    public ReportsMenu(IReportService report)
    {
        _report = report;
    }

    public async Task RunAsync()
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
}