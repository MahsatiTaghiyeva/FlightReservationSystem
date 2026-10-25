using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Services.Interfaces;

public interface IReservationService
{
    Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto dto);
    Task<ReservationResponseDto?> ConfirmReservationAsync(int reservationId);
    Task CancelReservationAsync(int reservationId);
    Task ExpireReservationAsync(int reservationId);
    Task<List<ReservationSummaryDto>> GetAllReservationsAsync();
    Task<ReservationResponseDto?> GetReservationByIdAsync(int reservationId);
    Task<ReservationResponseDto?> GetReservationByCodeAsync(string reservationCode);
    Task<List<ReservationSummaryDto>> GetReservationsByFlightIdAsync(int flightId);
    Task<List<ReservationSummaryDto>> GetReservationsByPassengerIdAsync(int passengerId);
    Task<List<ReservationSummaryDto>> GetReservationsByStatusAsync(ReservationStatus status);
    Task<List<ReservationSummaryDto>> GetReservationsByDateIntervalAsync(DateTime startDate,DateTime endDate);
}