// AddFlightPriceRule()
// UpdateFlightPriceRule()
// RemoveFlightPriceRule()
// GetAllFlightPriceRules()
// GetFlightPriceRulesByFlightId()
using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;
namespace FlightReservationSystem.Business.Interfaces.Services;

public interface IReportService
{
    Task<IEnumerable<FlightPriceRuleDto>> GetAllFlightPriceRulesAsync();
    Task<FlightPriceRuleDto> GetFlightPriceRulesByFlightIdAsync(int flightId);
    Task<FlightPriceRuleDto> AddFlightPriceRuleAsync(AddFlightPriceRuleDto addFlightPriceRuleDto);
    Task<FlightPriceRuleDto> UpdateFlightPriceRuleAsync(int flightPriceRuleId,
        UpdateFlightPriceRuleDto updateFlightPriceRuleDto);
    Task<bool> RemoveFlightPriceRuleAsync(int flightPriceRuleId);
}