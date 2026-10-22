using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightReservationSystem.Entity.Entities
{
    public class BaseEntity : AuditEntity
    {
        public int Id { get; set; }
    }
}
