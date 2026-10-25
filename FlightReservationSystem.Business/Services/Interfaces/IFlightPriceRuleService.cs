using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;

namespace FlightReservationSystem.Business.Services.Interfaces;

public interface IFlightPriceRuleService
{
    Task<FlightPriceRuleResponseDto> AddFlightPriceRuleAsync(CreateFlightPriceRuleDto dto);
    Task<FlightPriceRuleResponseDto> UpdateFlightPriceRuleAsync(int ruleId,UpdateFlightPriceRuleDto dto);
    Task RemoveFlightPriceRuleAsync(int ruleId);
    Task<List<FlightPriceRuleResponseDto>> GetAllFlightPriceRulesAsync();
    Task<List<FlightPriceRuleResponseDto>> GetFlightPriceRulesByFlightIdAsync(int flightId);
}