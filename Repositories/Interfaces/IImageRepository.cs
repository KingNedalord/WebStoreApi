using WebStoreApi.Models;

namespace WebStoreApi.Repositories.Interfaces;

public interface IImageRepository
{
    Task<Image> AddAsync(Image image);
    Task<Image> ReplaceAsync(Guid id, byte[] newImageData);
    Task<bool> DeleteAsync(Guid id);
    Task<Image> GetByProductIdAsync(int productId);
    Task<Image> GetByIdAsync(Guid id);
}