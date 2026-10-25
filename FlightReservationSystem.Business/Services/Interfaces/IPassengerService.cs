using FlightReservationSystem.Business.DTOs.PassengerDto;
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;

namespace FlightReservationSystem.Business.Services.Interfaces;

public interface IPassengerService
{
    Task<PassengerResponseDto> AddPassengerAsync(CreatePassengerDto dto);
    Task<PassengerResponseDto> UpdatePassengerAsync(int passengerId,UpdatePassengerDto dto);
    Task RemovePassengerAsync(int passengerId);
    Task<List<PassengerResponseDto>> GetAllPassengersAsync();
    Task<PassengerResponseDto?> GetPassengerByIdAsync(int passengerId);
    Task<PassengerResponseDto?> GetPassengerByPassportNumberAsync(string passportNumber);
    Task<List<PassengerResponseDto>> SearchPassengersAsync(string searchTerm);
    Task<List<ReservationSummaryDto>> GetPassengerReservationsAsync(int passengerId);
    Task<List<TicketResponseDto>> GetPassengerTicketsAsync(int passengerId);
}