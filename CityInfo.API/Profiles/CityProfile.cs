using AutoMapper;

namespace CityInfo.API.Profiles;

public class CityProfile : Profile
{
    public CityProfile()
    {
        CreateMap<Entities.City, Models.CityWithoutPointsOfInterestDto>();
        CreateMap<Entities.City, Models.CityDto>();
        //CreateMap<Entities.City, Models.CityDto>()
        //    .ForMember(
        //        dest => dest.PointsOfInterests,
        //        opt => opt.MapFrom(src => src.PointsOfInterest));
        //CreateMap<Entities.PointOfInterest, Models.PointOfInterestDto>();
        //CreateMap<Models.PointOfInterestForCreationDto, Entities.PointOfInterest>();
        //CreateMap<Models.PointOfInterestForUpdateDto, Entities.PointOfInterest>();
        //CreateMap<Entities.PointOfInterest, Models.PointOfInterestForUpdateDto>();
    }
}
