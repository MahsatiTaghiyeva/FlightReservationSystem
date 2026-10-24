// AddPassenger()
// UpdatePassenger()
// RemovePassenger()
// GetAllPassengers()
// GetPassengerById()
// GetPassengerByPassportNumber()
// SearchPassengers()
// GetPassengerReservations()
// GetPassengerTickets()
using FlightReservationSystem.Entity.Entities;
public interface IPassengerService
{
    Task AddPassenger(Passenger passenger);
    Task UpdatePassenger(Passenger passenger);
    Task RemovePassenger(int passengerId);
    Task<IEnumerable<Passenger>> GetAllPassengers();
    Task<Passenger> GetPassengerById(int passengerId);
    Task<Passenger> GetPassengerByPassportNumber(string passportNumber);
    Task<IEnumerable<Passenger>> SearchPassengers(string searchTerm);
    Task<IEnumerable<Reservation>> GetPassengerReservations(int passengerId);
    Task<IEnumerable<Ticket>> GetPassengerTickets(int passengerId);
}