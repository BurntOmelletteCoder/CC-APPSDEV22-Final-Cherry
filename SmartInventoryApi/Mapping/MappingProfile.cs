using AutoMapper;
using SmartInventoryApi.Models;
using SmartInventoryApi.DTOs;

namespace SmartInventoryApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>();

        CreateMap<ProductDto, Product>()
            .ForMember(p => p.Id, opt => opt.Ignore())
            .ForMember(p => p.CreatedAt, opt => opt.Ignore());
    }
}