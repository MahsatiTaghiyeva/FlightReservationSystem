using FlightReservationSystem.Business.DTOs.AirportDto;
namespace FlightReservationSystem.Business.Services.Interfaces;
public interface IAirportService
{
    Task<AirportResponseDto> AddAirportAsync(CreateAirportDto dto);
    Task<AirportResponseDto> UpdateAirportAsync(int airportId,UpdateAirportDto dto);
    Task RemoveAirportAsync(int airportId);
    Task<List<AirportResponseDto>> GetAllAirportsAsync();
    Task<AirportResponseDto?> GetAirportByIdAsync(int airportId);
    Task<AirportResponseDto?> GetAirportByCodeAsync(string code);
    Task<List<AirportResponseDto>> SearchAirportsAsync(string searchTerm);
}