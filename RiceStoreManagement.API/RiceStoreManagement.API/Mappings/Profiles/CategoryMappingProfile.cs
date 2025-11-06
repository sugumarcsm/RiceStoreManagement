using AutoMapper;
using RiceStoreManagement.API.DTOs;
using RiceStoreManagement.API.Models;

namespace RiceStoreManagement.API.Mappings.Profiles
{
    /// <summary>
    /// Manages Category ↔ CategoryDto mappings with safe product references.
    /// Ensures that circular dependencies are avoided for EF serialization.
    /// </summary>
    public sealed class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ProductCount,
                    opt => opt.MapFrom(src => src.Products != null ? src.Products.Count : 0))
                .ForMember(dest => dest.Products,
                    opt => opt.MapFrom(src => src.Products))
                .ReverseMap()
                .ForMember(dest => dest.Products, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAtUtc, opt => opt.Ignore());
        }
    }
}
