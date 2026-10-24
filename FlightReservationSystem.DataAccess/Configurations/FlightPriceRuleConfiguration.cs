using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightReservationSystem.DataAccess.Configurations;

public class FlightPriceRuleConfiguration
    : IEntityTypeConfiguration<FlightPriceRule>
{
    public void Configure(EntityTypeBuilder<FlightPriceRule> builder)
    {
        builder.ToTable("FlightPriceRules");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ClassType)
            .IsRequired();

        builder.Property(p => p.BasePrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.AvailableSeatLimit)
            .IsRequired();

        builder.Property(p => p.DiscountPercentage)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.HasIndex(p => new { p.FlightId, p.ClassType })
            .IsUnique();

        builder.HasOne(p => p.Flight)
            .WithMany(f => f.FlightPriceRules)
            .HasForeignKey(p => p.FlightId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}