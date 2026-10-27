using AutoMapper;
using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using FlightReservationSystem.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class AircraftService : IAircraftService
{
    private readonly IGenericRepository<Aircraft> _aircraftRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IMapper _mapper;

    public AircraftService(
        IGenericRepository<Aircraft> aircraftRepository,
        IGenericRepository<Flight> flightRepository,
        IMapper mapper)
    {
        _aircraftRepository = aircraftRepository;
        _flightRepository = flightRepository;
        _mapper = mapper;
    }

    public async Task<AircraftResponseDto> AddAircraft(
        CreateAircraftDto dto)
    {
        var aircraft = _mapper.Map<Aircraft>(dto);

        await _aircraftRepository.AddAsync(aircraft);
        await _aircraftRepository.SaveChangesAsync();

        return _mapper.Map<AircraftResponseDto>(aircraft);
    }

    public async Task<AircraftResponseDto> UpdateAircraft(
        int aircraftId,
        UpdateAircraftDto dto)
    {
        var aircraft = await _aircraftRepository.GetByIdAsync(aircraftId);

        if (aircraft is null)
        {
            throw new KeyNotFoundException(
                $"Aircraft with ID {aircraftId} was not found.");
        }

        _mapper.Map(dto, aircraft);

        await _aircraftRepository.UpdateAsync(aircraft);
        await _aircraftRepository.SaveChangesAsync();

        return _mapper.Map<AircraftResponseDto>(aircraft);
    }

    public async Task RemoveAircraft(int aircraftId)
    {
        var aircraft = await _aircraftRepository.GetByIdAsync(aircraftId);

        if (aircraft is null)
        {
            throw new KeyNotFoundException(
                $"Aircraft with ID {aircraftId} was not found.");
        }

        await _aircraftRepository.DeleteAsync(aircraft);
        await _aircraftRepository.SaveChangesAsync();
    }

    public async Task<List<AircraftResponseDto>> GetAllAircrafts()
    {
        var aircrafts = await _aircraftRepository.GetAllAsync();

        return _mapper.Map<List<AircraftResponseDto>>(aircrafts);
    }

    public async Task<AircraftResponseDto?> GetAircraftById(int aircraftId)
    {
        var aircraft = await _aircraftRepository.GetByIdAsync(aircraftId);

        if (aircraft == null)
        {
            return null;
        }
        else
        {
            return _mapper.Map<AircraftResponseDto>(aircraft);
        }
    }

    public async Task<List<AircraftResponseDto>> GetAircraftsByStatus(
        AircraftStatus status)
    {
        var aircrafts = await _aircraftRepository
            .Query() // IQueryable, allows you to build a database query
            .Where(a => a.Status == status)
            .ToListAsync();

        return _mapper.Map<List<AircraftResponseDto>>(aircrafts);
    }

    public async Task<List<FlightResponseDto>> GetAircraftFlights(
        int aircraftId)
    {
        var aircraftExists = await _aircraftRepository
            .Query()
            .AnyAsync(a => a.Id == aircraftId);

        if (!aircraftExists)
        {
            throw new KeyNotFoundException(
                $"Aircraft with ID {aircraftId} was not found.");
        }

        var flights = await _flightRepository
            .Query()
            .Where(f => f.AircraftId == aircraftId)
            .Include(f => f.Aircraft)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .ToListAsync();

        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
}