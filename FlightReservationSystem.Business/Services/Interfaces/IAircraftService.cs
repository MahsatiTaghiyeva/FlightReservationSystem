using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Entity.Enums;
namespace FlightReservationSystem.Business.Services.Interfaces;
public interface IAircraftService
{
    Task<AircraftResponseDto> AddAircraft(CreateAircraftDto dto);
    Task<AircraftResponseDto> UpdateAircraft(int aircraftId, UpdateAircraftDto dto);
    Task RemoveAircraft(int aircraftId);
    Task<List<AircraftResponseDto>> GetAllAircrafts();
    Task<AircraftResponseDto?> GetAircraftById(int aircraftId);
    Task<List<AircraftResponseDto>> GetAircraftsByStatus(AircraftStatus status);
    Task<List<FlightResponseDto>> GetAircraftFlights(int aircraftId);
}