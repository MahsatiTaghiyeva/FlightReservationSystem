using System;
namespace FlightReservationSystem.Entity.Entities
{
    public class AuditEntity
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
