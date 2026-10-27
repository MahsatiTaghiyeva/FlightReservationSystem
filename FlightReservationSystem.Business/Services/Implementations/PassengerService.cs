using AutoMapper;
using FlightReservationSystem.Business.DTOs.PassengerDto;
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class PassengerService : IPassengerService
{
    private readonly IGenericRepository<Passenger> _passengerRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IMapper _mapper;

    public PassengerService(
        IGenericRepository<Passenger> passengerRepository,
        IGenericRepository<Reservation> reservationRepository,
        IGenericRepository<Ticket> ticketRepository,
        IMapper mapper)
    {
        _passengerRepository = passengerRepository;
        _reservationRepository = reservationRepository;
        _ticketRepository = ticketRepository;
        _mapper = mapper;
    }

    public async Task<PassengerResponseDto> AddPassengerAsync(
        CreatePassengerDto dto)
    {
        var passenger = _mapper.Map<Passenger>(dto);

        await _passengerRepository.AddAsync(passenger);
        await _passengerRepository.SaveChangesAsync();

        return _mapper.Map<PassengerResponseDto>(passenger);
    }

    public async Task<PassengerResponseDto> UpdatePassengerAsync(
        int passengerId,
        UpdatePassengerDto dto)
    {
        var passenger =
            await _passengerRepository.GetByIdAsync(passengerId);

        if (passenger is null)
            throw new KeyNotFoundException(
                $"Passenger {passengerId} was not found.");

        _mapper.Map(dto, passenger);

        await _passengerRepository.UpdateAsync(passenger);
        await _passengerRepository.SaveChangesAsync();

        return _mapper.Map<PassengerResponseDto>(passenger);
    }

    public async Task RemovePassengerAsync(int passengerId)
    {
        var passenger =
            await _passengerRepository.GetByIdAsync(passengerId);

        if (passenger is null)
            throw new KeyNotFoundException(
                $"Passenger {passengerId} was not found.");

        await _passengerRepository.DeleteAsync(passenger);
        await _passengerRepository.SaveChangesAsync();
    }

    public async Task<List<PassengerResponseDto>> GetAllPassengersAsync()
    {
        var passengers = await _passengerRepository.GetAllAsync();

        return _mapper.Map<List<PassengerResponseDto>>(passengers);
    }

    public async Task<PassengerResponseDto?> GetPassengerByIdAsync(
        int passengerId)
    {
        var passenger =
            await _passengerRepository.GetByIdAsync(passengerId);

        return passenger is null
            ? null
            : _mapper.Map<PassengerResponseDto>(passenger);
    }

    public async Task<PassengerResponseDto?>
        GetPassengerByPassportNumberAsync(string passportNumber)
    {
        var passenger = await _passengerRepository
            .Query()
            .FirstOrDefaultAsync(
                p => p.PassportNumber == passportNumber);

        return passenger is null
            ? null
            : _mapper.Map<PassengerResponseDto>(passenger);
    }

    public async Task<List<PassengerResponseDto>> SearchPassengersAsync(
        string searchTerm)
    {
        searchTerm = searchTerm.Trim();// This line removes unnecessary spaces from the beginning and end of a string

        var passengers = await _passengerRepository
            .Query()
            .Where(p =>
                p.FullName.Contains(searchTerm) ||
                p.Email.Contains(searchTerm) ||
                p.PassportNumber.Contains(searchTerm))
            .ToListAsync();

        return _mapper.Map<List<PassengerResponseDto>>(passengers);
    }

    public async Task<List<ReservationSummaryDto>>
        GetPassengerReservationsAsync(int passengerId)
    {
        var passengerExists = await _passengerRepository
            .Query()
            .AnyAsync(p => p.Id == passengerId);

        if (!passengerExists)
            throw new KeyNotFoundException(
                $"Passenger {passengerId} was not found.");

        var reservations = await _reservationRepository
            .Query()
            .Where(r => r.PassengerId == passengerId)
            .Include(r => r.Passenger)
            .Include(r => r.Flight)
            .ToListAsync();

        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<List<TicketResponseDto>>
        GetPassengerTicketsAsync(int passengerId)
    {
        var passengerExists = await _passengerRepository
            .Query()
            .AnyAsync(p => p.Id == passengerId);

        if (!passengerExists)
            throw new KeyNotFoundException(
                $"Passenger {passengerId} was not found.");

        var tickets = await _ticketRepository
            .Query()
            .Where(t => t.Reservation.PassengerId == passengerId)
            .Include(t => t.Reservation)
                .ThenInclude(r => r.Flight)
            .ToListAsync();

        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }
}