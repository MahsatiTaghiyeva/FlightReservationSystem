using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FlightReservationSystem.Entity.Entities
{
    public class Airport : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public List<Flight> DepartingFlights { get; set; }
        public List<Flight> ArrivingFlights { get; set; } 
        public Airport()
        {
            DepartingFlights = new List<Flight>();
            ArrivingFlights = new List<Flight>();
        }

    }
}
