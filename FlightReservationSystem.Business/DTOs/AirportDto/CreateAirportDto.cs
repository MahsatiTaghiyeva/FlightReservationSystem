using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightReservationSystem.Business.DTOs.AirportDto
{
    public class CreateAirportDto
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
    }
}
