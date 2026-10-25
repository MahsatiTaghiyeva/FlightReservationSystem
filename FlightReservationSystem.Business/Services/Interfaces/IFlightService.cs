using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Services.Interfaces;

public interface IFlightService
{
    Task<FlightResponseDto> CreateFlightAsync(CreateFlightDto dto);
    Task<FlightResponseDto> UpdateFlightAsync(int flightId,UpdateFlightDto dto);
    Task CancelFlightAsync(int flightId);
    Task<List<FlightResponseDto>> GetAllFlightsAsync();
    Task<FlightResponseDto?> GetFlightByIdAsync(int flightId);
    Task<FlightResponseDto?> GetFlightByNumberAsync(string flightNumber);
    Task<List<AvailableFlightResponseDto>> SearchFlightsAsync(FlightSearchDto searchDto);
    Task<List<FlightResponseDto>> GetFlightsByDateIntervalAsync(DateTime startDate,DateTime endDate);
    Task<List<FlightResponseDto>> GetFlightsByStatusAsync(FlightStatus status);
    Task<List<AvailableFlightResponseDto>> GetAvailableFlightsAsync();
    Task<int> GetAvailableSeatsAsync(int flightId,ClassType classType);
}