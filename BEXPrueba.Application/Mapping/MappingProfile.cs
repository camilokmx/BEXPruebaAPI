using AutoMapper;
using BEXPrueba.Application.DTOs.City;
using BEXPrueba.Application.DTOs.Country;
using BEXPrueba.Application.DTOs.State;
using BEXPrueba.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BEXPrueba.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Country
            CreateMap<Country, CountryDTO>();
            CreateMap<CreateCountryDTO, Country>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.States, opt => opt.Ignore());

            //State
            CreateMap<State, StateDTO>()
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.Name));

            CreateMap<CreateStateDTO, State>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.Cities, opt => opt.Ignore());

            //Cities
            CreateMap<City, CityDTO>()
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State.Name)); 

            CreateMap<CreateCityDTO, City>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());
        }
    }
}
