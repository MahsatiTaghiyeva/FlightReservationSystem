namespace FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;

    public class CreateReservationDto
    {
        public int PassengerId { get; set; }
        public int FlightId { get; set; }
        public List<TicketResponseDto> Tickets { get; set; } = new();
    }

