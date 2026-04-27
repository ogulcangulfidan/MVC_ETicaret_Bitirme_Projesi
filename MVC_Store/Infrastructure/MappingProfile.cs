using AutoMapper;
using Entites.DTO;
using Entites.Models;
using Microsoft.AspNetCore.Identity;
namespace MVC_Store.Infrastructure
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<ProductDtoForInsertion, Product>();
            CreateMap<ProductDtoForUpdate, Product>().ReverseMap();
            CreateMap<CategoryDtoForInsertion, Category>();
            //UserDtofor Creation ı IdentityUser a mapledik...
            CreateMap<UserDtoForCreation, IdentityUser>();
        }
    }
}
