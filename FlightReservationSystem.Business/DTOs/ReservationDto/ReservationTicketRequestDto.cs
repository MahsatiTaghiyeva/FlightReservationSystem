
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class ReservationTicketRequestDto
    {
        public int SeatNumber { get; set; } 
        public ClassType ClassType { get; set; }
    }
}
