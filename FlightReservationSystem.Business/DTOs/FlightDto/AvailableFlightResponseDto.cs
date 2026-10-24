
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.FlightDto
{
    public class AvailableFlightResponseDto
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public string DepartureAirport { get; set; } = null!;
        public string ArrivalAirport { get; set; } = null!;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int AvailableEconomySeats { get; set; }
        public int AvailableBusinessSeats { get; set; }
        public decimal MinimumPrice { get; set; }
    }
}
