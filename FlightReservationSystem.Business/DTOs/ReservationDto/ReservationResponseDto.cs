using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.ReservationDto
{
    public class ReservationResponseDto
    {
        public int Id { get; set; }
        public string ReservationCode { get; set; } = null!;
        public string PassengerName { get; set; } = null!;
        public int FlightNumber { get; set; }
        public DateTime ReservationDate { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public int Tickets { get; set; }
    }
}
