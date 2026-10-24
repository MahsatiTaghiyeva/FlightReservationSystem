// Id
// FlightId
// ClassType
// BasePrice
// AvailableSeatLimit
// DiscountPercentage
using FlightReservationSystem.Entity.Enums;
public class FlightPriceRuleResponseDto
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public int AvailableSeatLimit { get; set; }
    public decimal DiscountPercentage { get; set; }
}