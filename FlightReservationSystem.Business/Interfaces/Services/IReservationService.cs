// CreateReservation()
// ConfirmReservation()
// CancelReservation()
// ExpireReservation()
// GetAllReservations()
// GetReservationById()
// GetReservationByCode()
// GetReservationsByFlightId()
// GetReservationsByPassengerId()
// GetReservationsByStatus()
// GetReservationsByDateInterval()
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Entity.Enums;
namespace FlightReservationSystem.Business.Interfaces.Services;
public interface IReservationService
{
    Task<ReservationDto> CreateReservation(CreateReservationDto createReservationDto);
    Task<ReservationDto> ConfirmReservation(Guid reservationId);
    Task<ReservationDto> CancelReservation(Guid reservationId);
    Task<ReservationDto> ExpireReservation(Guid reservationId);
    Task<IEnumerable<ReservationDto>> GetAllReservations();
    Task<ReservationDto> GetReservationById(Guid reservationId);
    Task<ReservationDto> GetReservationByCode(string reservationCode);
    Task<IEnumerable<ReservationDto>> GetReservationsByFlightId(Guid flightId);
    Task<IEnumerable<ReservationDto>> GetReservationsByPassengerId(Guid passengerId);
    Task<IEnumerable<ReservationDto>> GetReservationsByStatus(ReservationStatus status);
    Task<IEnumerable<ReservationDto>> GetReservationsByDateInterval(DateTime startDate, DateTime endDate);
}