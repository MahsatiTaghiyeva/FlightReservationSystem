// BasePrice
// AvailableSeatLimit
// DiscountPercentage
using FlightReservationSystem.Entity.Enums;
public class UpdateFlightPriceRuleDto
{
    public decimal BasePrice { get; set; }
    public int AvailableSeatLimit { get; set; }
    public decimal DiscountPercentage { get; set; }
}   