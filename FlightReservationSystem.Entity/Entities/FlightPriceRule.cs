using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Entities
{
    public class FlightPriceRule : BaseEntity
    {
        public int FlightId { get; set; }
        public ClassType ClassType { get; set; }
        public decimal BasePrice { get; set; }
        public int AvailableSeatLimit { get; set; }
        public decimal DiscountPercentage { get; set; }
        public Flight Flight { get; set; } = null!;
    }
}
