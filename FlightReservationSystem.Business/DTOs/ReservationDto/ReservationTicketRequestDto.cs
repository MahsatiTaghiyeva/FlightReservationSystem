using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class ReservationTicketRequestDto
    {
        public int SeatNumber { get; set; } 
        public ClassType ClassType { get; set; }
    }
}
