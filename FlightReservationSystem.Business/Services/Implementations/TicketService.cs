using AutoMapper;
using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Context;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context; // Access to database through EF core
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<FlightPriceRule> _priceRuleRepository;
    private readonly IMapper _mapper; // Automapper

// Constructor
    public TicketService(
        AppDbContext context,
        IGenericRepository<Ticket> ticketRepository,
        IGenericRepository<Reservation> reservationRepository,
        IGenericRepository<FlightPriceRule> priceRuleRepository,
        IMapper mapper)
    {
        _context = context;
        _ticketRepository = ticketRepository;
        _reservationRepository = reservationRepository;
        _priceRuleRepository = priceRuleRepository;
        _mapper = mapper;
    }

    public async Task<TicketResponseDto> BookTicketAsync(
        int reservationId,
        string seatNumber,
        ClassType classType)
    {
        if (string.IsNullOrWhiteSpace(seatNumber))
            throw new ArgumentException("Seat number is required.");

        seatNumber = seatNumber.Trim();

        var reservation = await _reservationRepository
            .Query()
            .Include(r => r.Flight)
                .ThenInclude(f => f.Aircraft)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation is null)
            throw new KeyNotFoundException("Reservation was not found.");

        if (reservation.Status != ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "Tickets can only be added to confirmed reservations.");
        }

        var seatAvailable = await ValidateSeatAvailabilityAsync(
            reservation.FlightId, seatNumber);

        if (!seatAvailable)
            throw new InvalidOperationException(
                $"Seat {seatNumber} is already booked.");

        var priceRule = await _priceRuleRepository
            .Query()
            .FirstOrDefaultAsync(r =>
                r.FlightId == reservation.FlightId &&
                r.ClassType == classType);

        if (priceRule is null)
            throw new InvalidOperationException(
                $"No price rule exists for {classType} class.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var basePrice = priceRule.BasePrice;
            var finalPrice = basePrice *
                (1 - priceRule.DiscountPercentage / 100m);

            var ticket = new Ticket
            {
                ReservationId = reservationId,
                SeatNumber = seatNumber,
                ClassType = classType,
                BasePrice = basePrice,
                FinalPrice = finalPrice,
                Status = TicketStatus.Active
            };

            await _ticketRepository.AddAsync(ticket);

            reservation.TotalPrice += finalPrice;

            await _reservationRepository.UpdateAsync(reservation);
            await _ticketRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            return _mapper.Map<TicketResponseDto>(ticket);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task CancelTicketAsync(int ticketId)
    {
        var ticket = await _ticketRepository
            .GetByIdAsync(ticketId);

        if (ticket is null)
            throw new KeyNotFoundException("Ticket was not found.");

        if (ticket.Status == TicketStatus.Cancelled)
            throw new InvalidOperationException(
                "This ticket is already cancelled.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            ticket.Status = TicketStatus.Cancelled;

            var reservation = await _reservationRepository
                .GetByIdAsync(ticket.ReservationId);

            if (reservation is not null)
            {
                reservation.TotalPrice = Math.Max(
                    0m,
                    reservation.TotalPrice - ticket.FinalPrice);

                await _reservationRepository.UpdateAsync(reservation);
            }

            await _ticketRepository.UpdateAsync(ticket);
            await _ticketRepository.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<TicketResponseDto>> GetAllTicketsAsync()
    {
        var tickets = await _ticketRepository
            .Query()
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .ToListAsync();

        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<TicketResponseDto?> GetTicketByIdAsync(int ticketId)
    {
        var ticket = await _ticketRepository
            .Query()
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        return ticket is null
            ? null
            : _mapper.Map<TicketResponseDto>(ticket);
    }

    public async Task<List<TicketResponseDto>>
        GetTicketsByReservationIdAsync(int reservationId)
    {
        var tickets = await _ticketRepository
            .Query()
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .Where(t => t.ReservationId == reservationId)
            .ToListAsync();

        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<List<TicketResponseDto>>
        GetTicketsByFlightIdAsync(int flightId)
    {
        var tickets = await _ticketRepository
            .Query()
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .Where(t => t.Reservation.FlightId == flightId)
            .ToListAsync();

        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<List<TicketResponseDto>>
        GetTicketsByStatusAsync(TicketStatus status)
    {
        var tickets = await _ticketRepository
            .Query()
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .Where(t => t.Status == status)
            .ToListAsync();

        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<bool> ValidateSeatAvailabilityAsync(
        int flightId,
        string seatNumber)
    {
        var flightExists = await _context.Flights
            .AnyAsync(f => f.Id == flightId);

        if (!flightExists)
            throw new KeyNotFoundException("Flight was not found.");

        seatNumber = seatNumber.Trim();

        return !await _ticketRepository
            .Query()
            .AnyAsync(t =>
                t.Reservation.FlightId == flightId &&
                t.SeatNumber == seatNumber &&
                t.Status != TicketStatus.Cancelled);
    }
}