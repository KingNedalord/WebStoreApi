using WebStoreApi.Models;

namespace WebStoreApi.Repositories.Interfaces;

public interface IProductRepository
{
    Task<Product> AddAsync(Product product);
    Task<Product> DecreaseStockAsync(int id, int amount);
    Task<Product> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAvailableAsync(int? limit, int? offset);
    Task<bool> DeleteAsync(int id);
    Task<Product> UpdateImageIdAsync(int productId, Guid imageId);
}