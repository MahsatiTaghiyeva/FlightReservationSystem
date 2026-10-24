
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.DTOs.FlightDto
{
    public class AvailableFlightResponseDto
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = null!;
        public int DepartureAirport { get; set; }
        public int ArrivalAirport { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int AvailableEconomySeats { get; set; }
        public int AvailableBusinessSeats { get; set; }
        public decimal MinimumPrice { get; set; }
    }
}
