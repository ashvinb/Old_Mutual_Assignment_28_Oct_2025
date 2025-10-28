using AutoMapper;
using CountryExplorer.Application.DTOs;
using CountryExplorer.Domain.Entities;

namespace CountryExplorer.Application.Mappings;

public class CountryMappingProfile : Profile
{
    public CountryMappingProfile()
    {
        CreateMap<Country, CountryDto>()
            .ForMember(dest => dest.Flag, opt => opt.MapFrom(src => src.FlagUrl));
        
        CreateMap<Country, CountryDetailsDto>()
            .ForMember(dest => dest.Flag, opt => opt.MapFrom(src => src.FlagUrl));
    }
}
