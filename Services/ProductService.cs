using AutoMapper;
using WebStoreApi.DTOs.ProductDTOs;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductResponseDto> AddAsync(CreateProductDto dto)
    {
        // == used to check if both are null or both are not null(this case should throw an exception)
        if (dto.SupplierId == 0 == dto.Supplier is null)
        {
            throw new ArgumentException("Either SupplierId or Supplier must be provided.");
        }
        
        var product = _mapper.Map<Product>(dto);
        if (dto.SupplierId is not null)
        {
            product.SupplierId = dto.SupplierId.Value;
        }
        else
        {
            product.Supplier = _mapper.Map<Supplier>(dto.Supplier);
        }
        
        var newProduct = await _repository.AddAsync(product);
        return _mapper.Map<ProductResponseDto>(newProduct);
    }

    public async Task<ProductResponseDto> DecreaseStockAsync(int id, int amount)
    {
        var product = await _repository.DecreaseStockAsync(id, amount);
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAvailableAsync(int? limit, int? offset)
    {
        var products = await _repository.GetAllAvailableAsync(limit, offset);
        return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<ProductResponseDto> UpdateImageAsync(int id, Guid imageId)
    {
        var product = await _repository.UpdateImageIdAsync(id, imageId);
        return _mapper.Map<ProductResponseDto>(product);
    }
}