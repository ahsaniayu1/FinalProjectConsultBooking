using AutoMapper;
using Consult.BL.DTO;
using Consult.BO.Models;
using System;

namespace Consult.BL.Profiles;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<Car, CarDTO>();

        CreateMap<Dealer, DealerDTO>();

        CreateMap<DealerCar, DealerCarDTO>()
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Car.Model))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Car.Type));

        CreateMap<ConsultHistory, ConsultHistoryDTO>()
            .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => src.Guest.FullName))
            .ForMember(dest => dest.CarModel, opt => opt.MapFrom(src => src.Car.Model))
            .ForMember(dest => dest.SalesPersonName, opt => opt.MapFrom(src => src.SalesPerson.FullName))
            .ForMember(dest => dest.DealerName, opt => opt .MapFrom(src => src.SalesPerson.Dealer.DealerName));

        CreateMap<ConsultHistoryInsertDTO, ConsultHistory>();
        CreateMap<ConsultHistoryUpdateDTO, ConsultHistory>();

        CreateMap<Guest, GuestDTO>();
        CreateMap<GuestInsertDTO, Guest>();

        CreateMap<SalesPerson, SalesPersonDTO>();
    }
}