using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FlightReservationSystem.DataAccess.Configurations
{
    internal class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
    {
        public void Configure(EntityTypeBuilder<Aircraft> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Model)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(a => a.RegistrationNumber)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(a => a.Capacity)
                .IsRequired();
            builder.Property(a => a.BusinessClassSeats)
                .IsRequired();
            builder.Property(a => a.EconomyClassSeats)
                .IsRequired();
            builder.Property(a => a.Status)
                .IsRequired();
            builder.HasMany(a => a.Flights)
                .WithOne()
                .HasForeignKey(f => f.AircraftId);
        }

        //public string Model { get; set; } = null!;
        //public string RegistrationNumber { get; set; } = null!;
        //public int Capacity { get; set; }
        //public int BusinessClassSeats { get; set; }
        //public int EconomyClassSeats { get; set; }
        //public AircraftStatus Status { get; set; }
        //public List<Flight> Flights { get; set; }
        //public Aircraft()
        //{
        //    Flights = new List<Flight>();
        //}
    }
}
