using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightReservationSystem.Entity.Entities
{
    public class Passenger : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string PassportNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public List<Reservation> Reservations { get; set; }
        public Passenger()
        {
            Reservations = new List<Reservation>();
        }
    }
}
