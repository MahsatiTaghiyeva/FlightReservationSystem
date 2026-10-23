using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Entities
{
    public class Flight : BaseEntity
    {
        public string FlightNumber { get; set; } = null!;
        public int AircraftId { get; set; }
        public int DepartureAirportId { get; set; }
        public int ArrivalAirportId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public FlightStatus Status { get; set; }
        public List<FlightPriceRule> FlightPriceRules { get; set; }
        public List<Reservation> Reservations { get; set; }
        public Aircraft Aircraft { get; set; } = null!;
        public Airport DepartureAirport { get; set; } = null!;
        public Airport ArrivalAirport { get; set; } = null!;
        public Flight()
        {
            FlightPriceRules = new List<FlightPriceRule>();
            Reservations = new List<Reservation>();
        }
    }
}
