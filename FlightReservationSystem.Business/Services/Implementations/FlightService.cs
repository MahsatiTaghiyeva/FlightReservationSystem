using AutoMapper;
using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class FlightService : IFlightService
{
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Aircraft> _aircraftRepository;
    private readonly IGenericRepository<Airport> _airportRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<FlightPriceRule> _priceRuleRepository;
    private readonly IMapper _mapper;

    public FlightService(
        IGenericRepository<Flight> flightRepository,
        IGenericRepository<Aircraft> aircraftRepository,
        IGenericRepository<Airport> airportRepository,
        IGenericRepository<Ticket> ticketRepository,
        IGenericRepository<FlightPriceRule> priceRuleRepository,
        IMapper mapper)
    {
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        _airportRepository = airportRepository;
        _ticketRepository = ticketRepository;
        _priceRuleRepository = priceRuleRepository;
        _mapper = mapper;
    }

    public async Task<FlightResponseDto> CreateFlightAsync(
        CreateFlightDto dto)
    {
        ValidateFlightTimes(dto.DepartureTime, dto.ArrivalTime);

        if (dto.DepartureAirportId == dto.ArrivalAirportId)
            throw new InvalidOperationException(
                "Departure and arrival airports must be different.");

        var aircraft = await _aircraftRepository
            .GetByIdAsync(dto.AircraftId);

        if (aircraft is null)
            throw new KeyNotFoundException("Aircraft was not found.");

        if (aircraft.Status != AircraftStatus.Active)
            throw new InvalidOperationException(
                "Only active aircraft can be assigned to flights.");

        var departureAirport = await _airportRepository
            .GetByIdAsync(dto.DepartureAirportId);

        var arrivalAirport = await _airportRepository
            .GetByIdAsync(dto.ArrivalAirportId);

        if (departureAirport is null || arrivalAirport is null)
            throw new KeyNotFoundException(
                "Departure or arrival airport was not found.");

        var flightNumberExists = await _flightRepository
            .Query()
            .AnyAsync(f => f.FlightNumber == dto.FlightNumber);

        if (flightNumberExists)
            throw new InvalidOperationException(
                "This flight number already exists.");

        var flight = _mapper.Map<Flight>(dto);
        flight.Status = FlightStatus.Scheduled;

        await _flightRepository.AddAsync(flight);
        await _flightRepository.SaveChangesAsync();

        return await GetRequiredFlightResponseAsync(flight.Id);
    }

    public async Task<FlightResponseDto> UpdateFlightAsync(
        int flightId,
        UpdateFlightDto dto)
    {
        var flight = await _flightRepository.GetByIdAsync(flightId);

        if (flight is null)
            throw new KeyNotFoundException("Flight was not found.");

        if (flight.Status is FlightStatus.Departed
            or FlightStatus.Completed
            or FlightStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This flight can no longer be updated.");
        }

        ValidateFlightTimes(dto.DepartureTime, dto.ArrivalTime);

        if (dto.DepartureAirportId == dto.ArrivalAirportId)
            throw new InvalidOperationException(
                "Departure and arrival airports must be different.");

        var aircraft = await _aircraftRepository
            .GetByIdAsync(dto.AircraftId);

        if (aircraft is null)
            throw new KeyNotFoundException("Aircraft was not found.");

        if (aircraft.Status != AircraftStatus.Active)
            throw new InvalidOperationException(
                "Only active aircraft can be assigned to flights.");

        var departureExists = await _airportRepository
            .Query()
            .AnyAsync(a => a.Id == dto.DepartureAirportId);

        var arrivalExists = await _airportRepository
            .Query()
            .AnyAsync(a => a.Id == dto.ArrivalAirportId);

        if (!departureExists || !arrivalExists)
            throw new KeyNotFoundException(
                "Departure or arrival airport was not found.");

        _mapper.Map(dto, flight);

        await _flightRepository.UpdateAsync(flight);
        await _flightRepository.SaveChangesAsync();

        return await GetRequiredFlightResponseAsync(flight.Id);
    }

    public async Task CancelFlightAsync(int flightId)
    {
        var flight = await _flightRepository.GetByIdAsync(flightId);

        if (flight is null)
            throw new KeyNotFoundException("Flight was not found.");

        if (flight.Status == FlightStatus.Completed
            || flight.Status == FlightStatus.Departed)
        {
            throw new InvalidOperationException(
                "A departed or completed flight cannot be cancelled.");
        }

        flight.Status = FlightStatus.Cancelled;

        await _flightRepository.UpdateAsync(flight);
        await _flightRepository.SaveChangesAsync();
    }

    public async Task<List<FlightResponseDto>> GetAllFlightsAsync()
    {
        var flights = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .ToListAsync();

        return _mapper.Map<List<FlightResponseDto>>(flights);
    }

    public async Task<FlightResponseDto?> GetFlightByIdAsync(int flightId)
    {
        var flight = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(f => f.Id == flightId);

        return flight is null
            ? null
            : _mapper.Map<FlightResponseDto>(flight);
    }

    public async Task<FlightResponseDto?> GetFlightByNumberAsync(
        string flightNumber)
    {
    
        var flight = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);

        if (flight == null)
        {
            return null;
        }

        var flightDto = _mapper.Map<FlightResponseDto>(flight);

        return flightDto;

    }

    public async Task<List<AvailableFlightResponseDto>> SearchFlightsAsync(
        FlightSearchDto searchDto)
    {
        var query = _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .Where(f => f.Status == FlightStatus.Scheduled
                     || f.Status == FlightStatus.Boarding);

        if (!string.IsNullOrWhiteSpace(searchDto.DepartureAirportCode))
        {
            query = query.Where(f =>
                f.DepartureAirport.Code ==
                searchDto.DepartureAirportCode);
        }

        if (!string.IsNullOrWhiteSpace(searchDto.ArrivalAirportCode))
        {
            query = query.Where(f =>
                f.ArrivalAirport.Code ==
                searchDto.ArrivalAirportCode);
        }

        if (searchDto.DepartureDate.HasValue)
        {
            var start = searchDto.DepartureDate.Value.Date;
            var end = start.AddDays(1);

            query = query.Where(f =>
                f.DepartureTime >= start &&
                f.DepartureTime < end);
        }

        var flights = await query.ToListAsync();
        var results = new List<AvailableFlightResponseDto>();

        foreach (var flight in flights)
        {
            var economySeats = await GetAvailableSeatsAsync(
                flight.Id, ClassType.Economy);

            var businessSeats = await GetAvailableSeatsAsync(
                flight.Id, ClassType.Business);

            if (searchDto.ClassType == ClassType.Economy
                && economySeats == 0)
                continue;

            if (searchDto.ClassType == ClassType.Business
                && businessSeats == 0)
                continue;

            var rules = await _priceRuleRepository
                .Query()
                .Where(r => r.FlightId == flight.Id)
                .ToListAsync();

            var eligiblePrices = rules
                .Where(r =>
                    searchDto.ClassType == null ||
                    r.ClassType == searchDto.ClassType)
                .Select(r =>
                    r.BasePrice *
                    (1 - r.DiscountPercentage / 100m))
                .Where(price =>
                    (!searchDto.MinPrice.HasValue ||
                     price >= searchDto.MinPrice.Value) &&
                    (!searchDto.MaxPrice.HasValue ||
                     price <= searchDto.MaxPrice.Value))
                .ToList();

            if (!eligiblePrices.Any())
                continue;

            results.Add(new AvailableFlightResponseDto
            {
                FlightId = flight.Id,
                FlightNumber = flight.FlightNumber,
                DepartureAirport =
                    $"{flight.DepartureAirport.Name} ({flight.DepartureAirport.Code})",
                ArrivalAirport =
                    $"{flight.ArrivalAirport.Name} ({flight.ArrivalAirport.Code})",
                DepartureTime = flight.DepartureTime,
                ArrivalTime = flight.ArrivalTime,
                AvailableEconomySeats = economySeats,
                AvailableBusinessSeats = businessSeats,
                MinimumPrice = eligiblePrices.Min()
            });
        }

        return results;
    }

    public async Task<List<FlightResponseDto>>
        GetFlightsByDateIntervalAsync(
            DateTime startDate,
            DateTime endDate)
    {
        if (startDate > endDate)
            throw new ArgumentException(
                "Start date must not be after end date.");

        var flights = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .Where(f =>
                f.DepartureTime >= startDate &&
                f.DepartureTime <= endDate)
            .ToListAsync();

        return _mapper.Map<List<FlightResponseDto>>(flights);
    }

    public async Task<List<FlightResponseDto>> GetFlightsByStatusAsync(
        FlightStatus status)
    {
        var flights = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .Where(f => f.Status == status)
            .ToListAsync();

        return _mapper.Map<List<FlightResponseDto>>(flights);
    }

    public async Task<List<AvailableFlightResponseDto>>
        GetAvailableFlightsAsync()
    {
        return await SearchFlightsAsync(new FlightSearchDto());
    }

    public async Task<int> GetAvailableSeatsAsync(
        int flightId,
        ClassType classType)
    {
        // Find the flight and load its aircraft.
        var flight = await _flightRepository
            .Query()
            .Include(f => f.Aircraft)
            .FirstOrDefaultAsync(f => f.Id == flightId);

        // Check whether the flight exists.
        if (flight == null)
        {
            throw new KeyNotFoundException("Flight was not found.");
        }

        // Check whether the flight is unavailable.
        if (flight.Status == FlightStatus.Cancelled ||
            flight.Status == FlightStatus.Completed ||
            flight.Status == FlightStatus.Departed)
        {
            return 0;
        }

        // Get the total seats for the selected class.
        int totalSeats;

        if (classType == ClassType.Business)
        {
            totalSeats = flight.Aircraft.BusinessClassSeats;
        }
        else
        {
            totalSeats = flight.Aircraft.EconomyClassSeats;
        }

        // Count tickets that have not been cancelled.
        var soldSeats = await _ticketRepository
            .Query()
            .CountAsync(t =>
                t.Reservation.FlightId == flightId &&
                t.ClassType == classType &&
                t.Status != TicketStatus.Cancelled);

        // Calculate and return the available seats.
        int availableSeats = totalSeats - soldSeats;

        if (availableSeats < 0)
        {
            availableSeats = 0;
        }
            return availableSeats;
    }

    private async Task<FlightResponseDto>
        GetRequiredFlightResponseAsync(int flightId)
    {
        var result = await GetFlightByIdAsync(flightId);

        if (result == null)
        {
            throw new KeyNotFoundException("The saved flight could not be found.");
        }

        return result;
    }

    private static void ValidateFlightTimes(
        DateTime departureTime,
        DateTime arrivalTime)
    {
        if (arrivalTime <= departureTime)
            throw new ArgumentException(
                "Arrival time must be after departure time.");
    }
}