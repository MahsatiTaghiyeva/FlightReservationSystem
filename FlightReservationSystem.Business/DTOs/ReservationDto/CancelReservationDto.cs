using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class CancelReservationDto
    {
        public string Reason { get; set; } = null!;
    }
}
