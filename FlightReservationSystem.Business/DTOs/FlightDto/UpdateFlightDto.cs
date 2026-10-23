using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.FlightDto
{
    public class UpdateFlightDto
    {
        public int AircraftId { get; set; }
        public int DepartureAirportId { get; set; }
        public int ArrivalAirportId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
    }
}
