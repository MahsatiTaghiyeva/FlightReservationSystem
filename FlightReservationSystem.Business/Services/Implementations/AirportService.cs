using AutoMapper;
using FlightReservationSystem.Business.DTOs.AirportDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class AirportService : IAirportService
{
    private readonly IGenericRepository<Airport> _airportRepository;
    private readonly IMapper _mapper;

    //Dependency Injection (DI)
    public AirportService(
        IGenericRepository<Airport> airportRepository,
        IMapper mapper)
    {
        _airportRepository = airportRepository;
        _mapper = mapper;
    }

    public async Task<AirportResponseDto> AddAirportAsync(
        CreateAirportDto dto)
    {
        var airport = _mapper.Map<Airport>(dto);

        await _airportRepository.AddAsync(airport);
        await _airportRepository.SaveChangesAsync();

        return _mapper.Map<AirportResponseDto>(airport);
    }

    public async Task<AirportResponseDto> UpdateAirportAsync(
        int airportId,
        UpdateAirportDto dto)
    {
        var airport = await _airportRepository.GetByIdAsync(airportId);

        if (airport is null)
            throw new KeyNotFoundException(
                $"Airport {airportId} was not found.");

        _mapper.Map(dto, airport);

        await _airportRepository.UpdateAsync(airport);
        await _airportRepository.SaveChangesAsync();

        return _mapper.Map<AirportResponseDto>(airport);
    }

    public async Task RemoveAirportAsync(int airportId)
    {
        var airport = await _airportRepository.GetByIdAsync(airportId);

        if (airport is null)
            throw new KeyNotFoundException(
                $"Airport {airportId} was not found.");

        await _airportRepository.DeleteAsync(airport);
        await _airportRepository.SaveChangesAsync();
    }

    public async Task<List<AirportResponseDto>> GetAllAirportsAsync()
    {
        var airports = await _airportRepository.GetAllAsync();

        return _mapper.Map<List<AirportResponseDto>>(airports);
    }

    public async Task<AirportResponseDto?> GetAirportByIdAsync(
        int airportId)
    {
        var airport = await _airportRepository.GetByIdAsync(airportId);

        if (airport is null)
        {
        return null;
        }

        var airportDto = _mapper.Map<AirportResponseDto>(airport);

        return airportDto;
    }

    public async Task<AirportResponseDto?> GetAirportByCodeAsync(
        string code)
    {
        var airport = await _airportRepository
            .Query()
            .FirstOrDefaultAsync(a => a.Code == code);

         if (airport is null)
        {
            return null;
        }

        var airportDto = _mapper.Map<AirportResponseDto>(airport);

        return airportDto;
    }

    public async Task<List<AirportResponseDto>> SearchAirportsAsync(
        string searchTerm)
    {
        searchTerm = searchTerm.Trim();

        var airports = await _airportRepository
            .Query()
            .Where(a =>
                a.Name.Contains(searchTerm) ||
                a.Code.Contains(searchTerm) ||
                a.City.Contains(searchTerm) ||
                a.Country.Contains(searchTerm))
            .ToListAsync();

        return _mapper.Map<List<AirportResponseDto>>(airports);
    }
}