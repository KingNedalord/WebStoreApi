using WebStoreApi.DTOs.ProductDTOs;

namespace WebStoreApi.Services.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> AddAsync(CreateProductDto dto);
    Task<ProductResponseDto> DecreaseStockAsync(int id, int amount);
    Task<ProductResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<ProductResponseDto>> GetAllAvailableAsync(int? limit, int? offset);
    Task<bool> DeleteAsync(int id);
    Task<ProductResponseDto> UpdateImageAsync(int id, Guid imageId);
}