using AutoMapper;
using RiceStoreManagement.API.DTOs;
using RiceStoreManagement.API.Models;

namespace RiceStoreManagement.API.Mappings.Profiles
{
    /// <summary>
    /// Handles Product ↔ ProductDto conversions.
    /// Prevents circular references, ensures Category flattening, and supports audit-safe reversals.
    /// </summary>
    public sealed class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.Category))
                .ReverseMap()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAtUtc, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());
        }
    }
}
