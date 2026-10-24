namespace FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Entity.Enums;
public class BookTicketDto
{
    public int ReservationId { get; set; }
    public string SeatNumber { get; set; } = null!;
    public ClassType ClassType { get; set; }
}