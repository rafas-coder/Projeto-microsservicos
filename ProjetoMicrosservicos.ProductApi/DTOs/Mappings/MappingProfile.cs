using AutoMapper;
using ProjetoMicrosservicos.ProductApi.Models;

namespace ProjetoMicrosservicos.ProductApi.DTOs.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Category, CategoryDTO>().ReverseMap();
        CreateMap<Product, ProductDTO>().ReverseMap();
    }
}
