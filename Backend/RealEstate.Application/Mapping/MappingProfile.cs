using AutoMapper;
using RealEstate.Core.DTOs;
using RealEstate.Core.Entities;
using System.Text.Json;

namespace RealEstate.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom<ImageUrlsResolver, string>(src => src.ImageUrls))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()));

        CreateMap<Property, PropertyDetailDto>()
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom<ImageUrlsResolver, string>(src => src.ImageUrls))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()));
    }
}

public class ImageUrlsResolver : IMemberValueResolver<Property, object, string, List<string>>
{
    public List<string> Resolve(Property source, object destination, string sourceMember, List<string> destMember, ResolutionContext context)
    {
        if (string.IsNullOrEmpty(sourceMember))
            return new List<string>();
        
        try
        {
            return JsonSerializer.Deserialize<List<string>>(sourceMember) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
