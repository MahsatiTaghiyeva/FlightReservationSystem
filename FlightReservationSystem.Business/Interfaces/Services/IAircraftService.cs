using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
public interface IAircraftService
{
    Task AddAircraft(Aircraft aircraft);
    Task UpdateAircraft(Aircraft aircraft);
    Task RemoveAircraft(int aircraftId);
    Task<IQueryable<Aircraft>> GetAllAircrafts();
    Task<Aircraft> GetAircraftById(int aircraftId);
    Task<IQueryable<Aircraft>> GetAircraftsByStatus(AircraftStatus status);
    Task<IQueryable<Flight>> GetAircraftFlights(int aircraftId);
}