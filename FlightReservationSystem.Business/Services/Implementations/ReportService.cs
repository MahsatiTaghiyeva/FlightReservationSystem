using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class ReportService : IReportService
{
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<FlightPriceRule> _priceRuleRepository;

    public ReportService(
        IGenericRepository<Flight> flightRepository,
        IGenericRepository<Ticket> ticketRepository,
        IGenericRepository<FlightPriceRule> priceRuleRepository)
    {
        _flightRepository = flightRepository;
        _ticketRepository = ticketRepository;
        _priceRuleRepository = priceRuleRepository;
    }

    public async Task<decimal> CalculateTicketPriceAsync(
        int flightId,
        ClassType classType)
    {
        var rule = await _priceRuleRepository
            .Query()
            .FirstOrDefaultAsync(r =>
                r.FlightId == flightId &&
                r.ClassType == classType);

        if (rule is null)
            throw new KeyNotFoundException(
                $"No price rule exists for {classType} class on flight {flightId}.");

        return await ApplyDiscountAsync(
            rule.BasePrice,
            rule.DiscountPercentage);
    }

    public Task<decimal> ApplyDiscountAsync(
        decimal basePrice,
        decimal discountPercentage)
    {
        if (basePrice < 0)
            throw new ArgumentOutOfRangeException(
                nameof(basePrice),
                "Base price cannot be negative.");

        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentOutOfRangeException(
                nameof(discountPercentage),
                "Discount must be between 0 and 100.");

        var finalPrice = basePrice *
            (1 - discountPercentage / 100m);

        return Task.FromResult(finalPrice);
    }

    public async Task<RevenueReportDto> GetFlightRevenueAsync(int flightId)
    {
        var flight = await _flightRepository
            .GetByIdAsync(flightId);

        if (flight is null)
            throw new KeyNotFoundException("Flight was not found.");

        var soldTickets = await _ticketRepository
            .Query()
            .Where(t =>
                t.Reservation.FlightId == flightId &&
                t.Status != TicketStatus.Cancelled)
            .ToListAsync();

        return new RevenueReportDto
        {
            FlightId = flight.Id,
            FlightNumber = flight.FlightNumber,
            SoldTicketCount = soldTickets.Count,
            TotalRevenue = soldTickets.Sum(t => t.FinalPrice)
        };
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _ticketRepository
            .Query()
            .Where(t => t.Status != TicketStatus.Cancelled)
            .SumAsync(t => (decimal?)t.FinalPrice) ?? 0m;
    }

    public async Task<int> GetAvailableSeatCountAsync(
        int flightId,
        ClassType classType)
    {
        var flight = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .FirstOrDefaultAsync(f => f.Id == flightId);

        if (flight is null)
            throw new KeyNotFoundException("Flight was not found.");

        if (flight.Status is FlightStatus.Cancelled
            or FlightStatus.Completed
            or FlightStatus.Departed)
            return 0;

        var capacity = classType == ClassType.Business
            ? flight.Aircraft.BusinessClassSeats
            : flight.Aircraft.EconomyClassSeats;

        var soldSeats = await _ticketRepository
            .Query()
            .CountAsync(t =>
                t.Reservation.FlightId == flightId &&
                t.ClassType == classType &&
                t.Status != TicketStatus.Cancelled);

        return Math.Max(0, capacity - soldSeats);
    }

    public async Task<int> GetSoldTicketCountAsync(int flightId)
    {
        var flightExists = await _flightRepository
            .Query()
            .AnyAsync(f => f.Id == flightId);

        if (!flightExists)
            throw new KeyNotFoundException("Flight was not found.");

        return await _ticketRepository
            .Query()
            .CountAsync(t =>
                t.Reservation.FlightId == flightId &&
                t.Status != TicketStatus.Cancelled);
    }
}