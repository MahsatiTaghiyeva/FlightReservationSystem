using FlightReservationSystem.Entity.Entities.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Entities
{
    public class Reservation : BaseEntity
    {
        public string ReservationCode { get; set; } = null!;
        public int PassengerId { get; set; }
        public int FlightId { get; set; }
        public DateTime ReservationDate { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public Passenger Passenger { get; set; } = null!;
        public Flight Flight { get; set; } = null!;
        public List<Ticket> Tickets { get; set; }
        public Reservation()
        {
            Tickets = new List<Ticket>();
        }
    }
}
