using FlightReservationSystem.Entity.Enums;
namespace FlightReservationSystem.Business.Services.Interfaces;
public interface IReportService
{
    Task<decimal> CalculateTicketPriceAsync(int flightId,ClassType classType);
    Task<decimal> ApplyDiscountAsync(decimal basePrice,decimal discountPercentage);
    Task<RevenueReportDto> GetFlightRevenueAsync(int flightId);
    Task<decimal> GetTotalRevenueAsync();
    Task<int> GetAvailableSeatCountAsync(int flightId,ClassType classType);
    Task<int> GetSoldTicketCountAsync(int flightId);
}