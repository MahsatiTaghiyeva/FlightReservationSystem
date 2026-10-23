using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Entities
{
    public class Aircraft : BaseEntity
    {
        public string Model { get; set; } = null!;
        public string RegistrationNumber { get; set; } = null!;
        public int Capacity { get; set; }
        public int BusinessClassSeats { get; set; }
        public int EconomyClassSeats { get; set; }
        public AircraftStatus Status { get; set; }
        public List<Flight> Flights { get; set; }
        public Aircraft()
        {
            Flights = new List<Flight>();
        }
    }
    
}
