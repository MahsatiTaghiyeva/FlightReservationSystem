// AddAirport()
// UpdateAirport()
// RemoveAirport()
// GetAllAirports()
// GetAirportById()
// GetAirportByCode()
// SearchAirports()
using FlightReservationSystem.Business.DTOs.AirportDto;
namespace FlightReservationSystem.Business.Interfaces.Services;
public interface IAirportService
{
    Task<AirportDto> AddAirportAsync(AddAirportDto addAirportDto);
    Task<AirportDto> UpdateAirportAsync(int airportId, UpdateAirportDto updateAirportDto);
    Task<bool> RemoveAirportAsync(int airportId);
    Task<IEnumerable<AirportDto>> GetAllAirportsAsync();
    Task<AirportDto> GetAirportByIdAsync(int airportId);
    Task<AirportDto> GetAirportByCodeAsync(string code);
    Task<IEnumerable<AirportDto>> SearchAirportsAsync(string searchTerm);
}