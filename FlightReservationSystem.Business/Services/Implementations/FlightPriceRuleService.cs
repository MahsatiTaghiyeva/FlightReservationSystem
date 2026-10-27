using AutoMapper;
using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;
using FlightReservationSystem.Business.Services.Interfaces;
using FlightReservationSystem.DataAccess.Repositories.Interfaces;
using FlightReservationSystem.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightReservationSystem.Business.Services.Implementations;

public class FlightPriceRuleService : IFlightPriceRuleService
{
    private readonly IGenericRepository<FlightPriceRule> _ruleRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IMapper _mapper;

    public FlightPriceRuleService(
        IGenericRepository<FlightPriceRule> ruleRepository,
        IGenericRepository<Flight> flightRepository,
        IMapper mapper)
    {
        _ruleRepository = ruleRepository;
        _flightRepository = flightRepository;
        _mapper = mapper;
    }

    public async Task<FlightPriceRuleResponseDto>
        AddFlightPriceRuleAsync(CreateFlightPriceRuleDto dto)
    {
        var flightExists = await _flightRepository // Access to flight database
            .Query()
            .AnyAsync(f => f.Id == dto.FlightId); // At least one flight mathces the condition

        if (!flightExists)
            throw new KeyNotFoundException(
                $"Flight {dto.FlightId} was not found.");

        var rule = _mapper.Map<FlightPriceRule>(dto);

        await _ruleRepository.AddAsync(rule);
        await _ruleRepository.SaveChangesAsync();

        return _mapper.Map<FlightPriceRuleResponseDto>(rule); //AutoMapper converts the DTO into a FlightPriceRule entity by mapping matching properties
    }

    public async Task<FlightPriceRuleResponseDto>
        UpdateFlightPriceRuleAsync(
            int ruleId,
            UpdateFlightPriceRuleDto dto)
    {
        var rule = await _ruleRepository.GetByIdAsync(ruleId);

        if (rule is null)
            throw new KeyNotFoundException(
                $"Price rule {ruleId} was not found.");

        _mapper.Map(dto, rule);

        await _ruleRepository.UpdateAsync(rule);
        await _ruleRepository.SaveChangesAsync();

        return _mapper.Map<FlightPriceRuleResponseDto>(rule);
    }

    public async Task RemoveFlightPriceRuleAsync(int ruleId)
    {
        var rule = await _ruleRepository.GetByIdAsync(ruleId);

        if (rule is null)
            throw new KeyNotFoundException(
                $"Price rule {ruleId} was not found.");

        await _ruleRepository.DeleteAsync(rule);
        await _ruleRepository.SaveChangesAsync();
    }

    public async Task<List<FlightPriceRuleResponseDto>>
        GetAllFlightPriceRulesAsync()
    {
        var rules = await _ruleRepository.GetAllAsync();

        return _mapper.Map<List<FlightPriceRuleResponseDto>>(rules);
    }

    public async Task<List<FlightPriceRuleResponseDto>>
        GetFlightPriceRulesByFlightIdAsync(int flightId)
    {
        var flightExists = await _flightRepository
            .Query()
            .AnyAsync(f => f.Id == flightId);

        if (!flightExists)
            throw new KeyNotFoundException(
                $"Flight {flightId} was not found.");

        var rules = await _ruleRepository
            .Query()
            .Where(r => r.FlightId == flightId)
            .ToListAsync();

        return _mapper.Map<List<FlightPriceRuleResponseDto>>(rules);
    }
}