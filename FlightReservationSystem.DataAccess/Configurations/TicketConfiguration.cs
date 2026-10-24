using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class TicketConfiguration
    : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.SeatNumber)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.ClassType)
            .IsRequired();

        builder.Property(t => t.BasePrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.FinalPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.Status)
            .IsRequired();

        builder.HasOne(t => t.Reservation)
            .WithMany(r => r.Tickets)
            .HasForeignKey(t => t.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.ReservationId, t.SeatNumber });
    }
}