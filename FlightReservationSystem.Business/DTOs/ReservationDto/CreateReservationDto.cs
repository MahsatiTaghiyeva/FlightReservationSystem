

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class CreateReservationDto
    {
        public int PassengerId { get; set; }
        public int FlightId { get; set; }
        public int Tickets { get; set; }
    }
}
