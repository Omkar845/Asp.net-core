using AutoMapper;
using InventoryDAL.Entities;
using Shared.Dtos;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InventoryAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductReadDto>();
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<RegisterDto, AppUser>().ForMember(dest => dest.Member, opt => opt.MapFrom(src => new Member
            {
                DisplayName = src.DisplayName,
                Gender = src.Gender!,
                City = src.City!,
                Country = src.Country!,
            })).ReverseMap();
            CreateMap<AppUser, AppUserDto>();
        }
    }

}
