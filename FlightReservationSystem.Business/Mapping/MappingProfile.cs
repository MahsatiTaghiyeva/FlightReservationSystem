using AutoMapper;

using FlightReservationSystem.Entity.Entities;

using FlightReservationSystem.Business.DTOs.AircraftDto;
using FlightReservationSystem.Business.DTOs.AirportDto;
using FlightReservationSystem.Business.DTOs.FlightDto;
using FlightReservationSystem.Business.DTOs.FlightPriceRuleDto;
using FlightReservationSystem.Business.DTOs.PassengerDto;
using FlightReservationSystem.Business.DTOs.ReservationDto;
using FlightReservationSystem.Business.DTOs.TicketDto;

namespace FlightReservationSystem.Business.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateAircraftDto, Aircraft>();

        CreateMap<UpdateAircraftDto, Aircraft>();

        CreateMap<Aircraft, AircraftResponseDto>();

        CreateMap<CreateAirportDto, Airport>();

        CreateMap<UpdateAirportDto, Airport>();

        CreateMap<Airport, AirportResponseDto>();

        CreateMap<CreateFlightDto, Flight>();

        CreateMap<UpdateFlightDto, Flight>();

        CreateMap<Flight, FlightResponseDto>()
            .ForMember(
                d => d.AircraftModel,
                o => o.MapFrom(s => s.Aircraft.Model))
            .ForMember(
                d => d.DepartureAirport,
                o => o.MapFrom(
                    s => s.DepartureAirport.Name + " (" +
                         s.DepartureAirport.Code + ")"))
            .ForMember(
                d => d.ArrivalAirport,
                o => o.MapFrom(
                    s => s.ArrivalAirport.Name + " (" +
                         s.ArrivalAirport.Code + ")"));

        CreateMap<CreateFlightPriceRuleDto, FlightPriceRule>();

        CreateMap<UpdateFlightPriceRuleDto, FlightPriceRule>();

        CreateMap<FlightPriceRule, FlightPriceRuleResponseDto>();

        CreateMap<CreatePassengerDto, Passenger>();

        CreateMap<UpdatePassengerDto, Passenger>();

        CreateMap<Passenger, PassengerResponseDto>();
        // Matching properties
        CreateMap<Reservation, ReservationSummaryDto>()
            .ForMember(
                d => d.PassengerName,
                o => o.MapFrom(s => s.Passenger.FullName))
            .ForMember(
                d => d.FlightNumber,
                o => o.MapFrom(s => s.Flight.FlightNumber));

        CreateMap<Reservation, ReservationResponseDto>()
            .ForMember(
                d => d.PassengerName,
                o => o.MapFrom(s => s.Passenger.FullName))
            .ForMember(
                d => d.FlightNumber,
                o => o.MapFrom(s => s.Flight.FlightNumber));

        CreateMap<Ticket, TicketResponseDto>()
            .ForMember(
                d => d.FlightNumber,
                o => o.MapFrom(
                    s => s.Reservation.Flight.FlightNumber));
    }
}