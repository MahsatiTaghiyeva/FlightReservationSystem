using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FlightReservationSystem.Entity.Entities;
namespace FlightReservationSystem.DataAccess.Configurations
{
    internal class AirportConfiguration 
    {
        public void Configure(EntityTypeBuilder<Airport> builder)
        {
            builder.HasKey(a => a.Id);

        }
    }
}
