using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class CreateReservationDto
    {
        public int PassengerId { get; set; }
        public int FlightId { get; set; }
        public int Tickets { get; set; }
    }
}
