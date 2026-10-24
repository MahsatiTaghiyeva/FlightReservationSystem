// BookTicket()
// CancelTicket()
// GetAllTickets()
// GetTicketById()
// GetTicketsByReservationId()
// GetTicketsByFlightId()
// GetTicketsByStatus()
// ValidateSeatAvailability()
using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Entity.Enums;
namespace FlightReservationSystem.Business.Interfaces.Services;
public interface ITicketService
{
    Task<BookTicketResponseDto> BookTicketAsync(BookTicketRequestDto request);
    Task<CancelTicketResponseDto> CancelTicketAsync(CancelTicketRequestDto request);
    Task<List<TicketDto>> GetAllTicketsAsync();
    Task<TicketDto> GetTicketByIdAsync(int ticketId);
    Task<List<TicketDto>> GetTicketsByReservationIdAsync(int reservationId);
    Task<List<TicketDto>> GetTicketsByFlightIdAsync(int flightId);
    Task<List<TicketDto>> GetTicketsByStatusAsync(TicketStatus status);
    Task<bool> ValidateSeatAvailabilityAsync(int flightId, int numberOfSeats);
}