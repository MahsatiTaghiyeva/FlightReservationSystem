using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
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
    }
}
