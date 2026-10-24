// Id
// ReservationId
// FlightNumber
// SeatNumber
// ClassType
// BasePrice
// FinalPrice
// Status
using FlightReservationSystem.Entity.Enums;
public class TicketResponseDto
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public string FlightNumber { get; set; } = null!;
    public string SeatNumber { get; set; } = null!;
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public TicketStatus Status { get; set; }
}