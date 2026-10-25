using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Services.Interfaces;

public interface ITicketService
{
    Task<TicketResponseDto> BookTicketAsync(int reservationId,string seatNumber,ClassType classType);
    Task CancelTicketAsync(int ticketId);
    Task<List<TicketResponseDto>> GetAllTicketsAsync();
    Task<TicketResponseDto?> GetTicketByIdAsync(int ticketId);
    Task<List<TicketResponseDto>> GetTicketsByReservationIdAsync(int reservationId);
    Task<List<TicketResponseDto>> GetTicketsByFlightIdAsync(int flightId);
    Task<List<TicketResponseDto>> GetTicketsByStatusAsync(TicketStatus status);
    Task<bool> ValidateSeatAvailabilityAsync(int flightId,string seatNumber);
}