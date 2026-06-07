using AutoMapper;
using WebStoreApi.DTOs.AddressDTOs;
using WebStoreApi.DTOs.ClientDTOs;
using WebStoreApi.DTOs.ImageDTOs;
using WebStoreApi.DTOs.ProductDTOs;
using WebStoreApi.DTOs.SupplierDTOs;
using WebStoreApi.Models;

namespace WebStoreApi.DTOs;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Client DTO
        CreateMap<CreateClientDto, Client>();
        CreateMap<Client, ClientResponseDto>();
        
        // Address DTO
        CreateMap<CreateAddressDto, Address>();
        
        // Product DTO
        CreateMap<CreateProductDto, Product>();
        CreateMap<Product, ProductResponseDto>();

        // Image DTO
        CreateMap<Image, ImageResponseDto>();

        // Supplier DTO
        CreateMap<CreateSupplierDto, Supplier>();
        CreateMap<Supplier, SupplierResponseDto>();
    }
}