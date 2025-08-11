using AutoMapper;
using ProductCatalogAPI.Models.Domain;
using ProductCatalogAPI.Models.DTO.Auth;

namespace ProductCatalogAPI.Models.Mappings
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<LoginDTORequest, LoginDTOResponse>().ReverseMap();
            CreateMap<LoginDTORequest, User>().ReverseMap();
            CreateMap<LoginDTOResponse, User>().ReverseMap();
            CreateMap<RegisterDTORequest, RegisterDTOResponse>().ReverseMap();
            CreateMap<RegisterDTORequest, User>().ReverseMap();
            CreateMap<RegisterDTOResponse, User>().ReverseMap();
        }
    }
}
