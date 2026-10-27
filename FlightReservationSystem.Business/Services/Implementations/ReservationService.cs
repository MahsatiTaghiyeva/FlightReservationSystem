using AutoMapper;
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Context;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class ReservationService : IReservationService
{
    private readonly AppDbContext _context;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<Passenger> _passengerRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<FlightPriceRule> _priceRuleRepository;
    private readonly IMapper _mapper;

    public ReservationService(
        AppDbContext context,
        IGenericRepository<Reservation> reservationRepository,
        IGenericRepository<Passenger> passengerRepository,
        IGenericRepository<Flight> flightRepository,
        IGenericRepository<Ticket> ticketRepository,
        IGenericRepository<FlightPriceRule> priceRuleRepository,
        IMapper mapper)
    {
        _context = context;
        _reservationRepository = reservationRepository;
        _passengerRepository = passengerRepository;
        _flightRepository = flightRepository;
        _ticketRepository = ticketRepository;
        _priceRuleRepository = priceRuleRepository;
        _mapper = mapper;
    }

    
public async Task<ReservationResponseDto> CreateReservationAsync(
    CreateReservationDto dto)
{
    if (dto.Tickets.Count == 0)
    {
        throw new ArgumentException(
            "A reservation must contain at least one ticket.");
    }

    // Check whether the passenger exists.
    var passengerExists = await _passengerRepository
        .Query()
        .AnyAsync(p => p.Id == dto.PassengerId);

    if (!passengerExists)
    {
        throw new KeyNotFoundException(
            $"Passenger {dto.PassengerId} was not found.");
    }

    // Find the flight and load its aircraft.
    var flight = await _flightRepository
        .Query()
        .Include(f => f.Aircraft)
        .FirstOrDefaultAsync(f => f.Id == dto.FlightId);

    if (flight == null)
    {
        throw new KeyNotFoundException(
            $"Flight {dto.FlightId} was not found.");
    }

    // Only scheduled or boarding flights can be booked.
    if (flight.Status != FlightStatus.Scheduled &&
        flight.Status != FlightStatus.Boarding)
    {
        throw new InvalidOperationException(
            "Reservations are only allowed for scheduled or boarding flights.");
    }

    // Get all requested seat numbers.
    var requestedSeats = dto.Tickets
        .Select(t => t.SeatNumber.Trim())
        .ToList();

    if (requestedSeats.Any(string.IsNullOrWhiteSpace))
    {
        throw new ArgumentException(
            "Seat numbers cannot be empty.");
    }

    // Prevent duplicate seat numbers in the same reservation.
    if (requestedSeats.Distinct(
            StringComparer.OrdinalIgnoreCase).Count()
        != requestedSeats.Count)
    {
        throw new InvalidOperationException(
            "The reservation contains duplicate seat numbers.");
    }

    // Create the reservation.
    var reservation = new Reservation
    {
        PassengerId = dto.PassengerId,
        FlightId = dto.FlightId,
        ReservationCode = Guid.NewGuid()
            .ToString("N")[..10]
            .ToUpperInvariant(),
        ReservationDate = DateTime.UtcNow,
        TotalPrice = 0,
        Status = ReservationStatus.Pending
    };

    await using (var transaction =
        await _context.Database.BeginTransactionAsync())
    {
        try
        {
            // Save the reservation to generate its ID.
            await _reservationRepository.AddAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            decimal totalPrice = 0;

            // Process each requested ticket.
            foreach (var requestedTicket in dto.Tickets)
            {
                var seatNumber = requestedTicket.SeatNumber.Trim();

                // Check whether the seat is already booked.
                var seatAlreadyBooked = await _ticketRepository
                .Query()
                .AnyAsync(t =>
                t.Reservation.FlightId == dto.FlightId &&
                t.SeatNumber == seatNumber &&
                t.Status != TicketStatus.Cancelled);
                if (seatAlreadyBooked)
                {
                    throw new InvalidOperationException(
                        $"Seat {seatNumber} is already booked.");
                }

                // Determine the total number of seats in this class.
                var totalSeats =
                    requestedTicket.ClassType == ClassType.Business
                        ? flight.Aircraft.BusinessClassSeats
                        : flight.Aircraft.EconomyClassSeats;

                // Count occupied seats in the requested class.
                var occupiedSeats = await _ticketRepository
                    .Query()
                    .CountAsync(t =>
                        t.Reservation.FlightId == dto.FlightId &&
                        t.ClassType == requestedTicket.ClassType &&
                        t.Status != TicketStatus.Cancelled);

                if (occupiedSeats >= totalSeats)
                {
                    throw new InvalidOperationException(
                        $"No {requestedTicket.ClassType} seats are available.");
                }

                // Find the price rule for the requested class.
                var priceRule = await _priceRuleRepository
                    .Query()
                    .FirstOrDefaultAsync(r =>
                        r.FlightId == dto.FlightId &&
                        r.ClassType == requestedTicket.ClassType);

                if (priceRule == null)
                {
                    throw new InvalidOperationException(
                        $"No price rule exists for {requestedTicket.ClassType} class.");
                }

                // Calculate the ticket price after the discount.
                var basePrice = priceRule.BasePrice;

                var finalPrice = basePrice *
                    (1 - priceRule.DiscountPercentage / 100m);

                // Create the ticket.
                var ticket = new Ticket
                {
                    ReservationId = reservation.Id,
                    SeatNumber = seatNumber,
                    ClassType = requestedTicket.ClassType,
                    BasePrice = basePrice,
                    FinalPrice = finalPrice,
                    Status = TicketStatus.Active
                };

                await _ticketRepository.AddAsync(ticket);

                // Add this ticket's price to the reservation total.
                totalPrice += finalPrice;
            }

            // Update the reservation's total price.
            reservation.TotalPrice = totalPrice;

            await _reservationRepository.UpdateAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            // Commit all database changes.
            await transaction.CommitAsync();
        }
        catch
        {
            // Roll back the transaction if an error occurs.
            await transaction.RollbackAsync();
            throw;
        }
    }

    // Retrieve the reservation after the transaction has finished.
    var result = await GetReservationByIdAsync(reservation.Id);

    if (result == null)
    {
        throw new InvalidOperationException(
            "The reservation was saved but could not be retrieved.");
    }

    return result;
}


    public async Task<ReservationResponseDto?> ConfirmReservationAsync(
        int reservationId)
    {
        var reservation = await _reservationRepository
            .GetByIdAsync(reservationId);

        if (reservation is null)
            throw new KeyNotFoundException("Reservation was not found.");

        if (reservation.Status != ReservationStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending reservations can be confirmed.");
        }

        reservation.Status = ReservationStatus.Confirmed;

        await _reservationRepository.UpdateAsync(reservation);
        await _reservationRepository.SaveChangesAsync();

        return await GetReservationByIdAsync(reservationId);
    }

    public async Task CancelReservationAsync(int reservationId)
    {
        var reservation = await _reservationRepository
            .GetByIdAsync(reservationId);

        if (reservation is null)
            throw new KeyNotFoundException("Reservation was not found.");

        if (reservation.Status == ReservationStatus.Cancelled ||
            reservation.Status == ReservationStatus.Expired)
        {
            throw new InvalidOperationException(
                "This reservation is already cancelled or expired.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            reservation.Status = ReservationStatus.Cancelled;

            var tickets = await _ticketRepository
                .Query()
                .Where(t => t.ReservationId == reservationId)
                .ToListAsync();

            foreach (var ticket in tickets)
            {
                ticket.Status = TicketStatus.Cancelled;
                await _ticketRepository.UpdateAsync(ticket);
            }

            await _reservationRepository.UpdateAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task ExpireReservationAsync(int reservationId)
    {
        var reservation = await _reservationRepository
            .GetByIdAsync(reservationId);

        if (reservation is null)
            throw new KeyNotFoundException("Reservation was not found.");

        if (reservation.Status != ReservationStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending reservations can expire.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            reservation.Status = ReservationStatus.Expired;

            var tickets = await _ticketRepository
                .Query()
                .Where(t => t.ReservationId == reservationId)
                .ToListAsync();

            foreach (var ticket in tickets)
            {
                ticket.Status = TicketStatus.Cancelled;
                await _ticketRepository.UpdateAsync(ticket);
            }

            await _reservationRepository.UpdateAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<ReservationSummaryDto>>
        GetAllReservationsAsync()
    {
        var reservations = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<ReservationResponseDto?> GetReservationByIdAsync(
        int reservationId)
    {
        var reservation = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Include(r => r.Tickets)
                .ThenInclude(t => t.Reservation)
                    .ThenInclude(r => r.Flight)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        return reservation is null
            ? null
            : _mapper.Map<ReservationResponseDto>(reservation);
    }

    public async Task<ReservationResponseDto?> GetReservationByCodeAsync(
        string reservationCode)
    {
        var reservation = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Include(r => r.Tickets)
                .ThenInclude(t => t.Reservation)
                    .ThenInclude(r => r.Flight)
            .FirstOrDefaultAsync(
                r => r.ReservationCode == reservationCode);

        return reservation is null
            ? null
            : _mapper.Map<ReservationResponseDto>(reservation);
    }

    public async Task<List<ReservationSummaryDto>>
        GetReservationsByFlightIdAsync(int flightId)
    {
        var reservations = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Where(r => r.FlightId == flightId)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<List<ReservationSummaryDto>>
        GetReservationsByPassengerIdAsync(int passengerId)
    {
        var reservations = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Where(r => r.PassengerId == passengerId)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<List<ReservationSummaryDto>>
        GetReservationsByStatusAsync(ReservationStatus status)
    {
        var reservations = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Where(r => r.Status == status)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<List<ReservationSummaryDto>>
        GetReservationsByDateIntervalAsync(
            DateTime startDate,
            DateTime endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "Start date must not be after end date.");
        }

        var reservations = await _reservationRepository
            .Query()
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .Where(r =>
                r.ReservationDate >= startDate &&
                r.ReservationDate <= endDate)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
}