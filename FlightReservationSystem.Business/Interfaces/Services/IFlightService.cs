// CreateFlight()
// UpdateFlight()
// CancelFlight()
// GetAllFlights()
// GetFlightById()
// GetFlightByNumber()
// SearchFlights()
// GetFlightsByDateInterval()
// GetFlightsByStatus()
// GetAvailableFlights()
// GetAvailableSeats()
using FlightReservationSystem.Business.DTOs.FlightDto;
public interface IFlightService
{
    Task<FlightDto> CreateFlightAsync(CreateFlightDto createFlightDto);
    Task<FlightDto> UpdateFlightAsync(int flightId, UpdateFlightDto updateFlightDto);
    Task<bool> CancelFlightAsync(int flightId);
    Task<IEnumerable<FlightDto>> GetAllFlightsAsync();
    Task<FlightDto> GetFlightByIdAsync(int flightId);
    Task<FlightDto> GetFlightByNumberAsync(string flightNumber);
    Task<IEnumerable<FlightDto>> SearchFlightsAsync(string searchTerm);
    Task<IEnumerable<FlightDto>> GetFlightsByDateIntervalAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<FlightDto>> GetFlightsByStatusAsync(FlightStatus status);
    Task<IEnumerable<FlightDto>> GetAvailableFlightsAsync();
    Task<IEnumerable<string>> GetAvailableSeatsAsync(int flightId);
}