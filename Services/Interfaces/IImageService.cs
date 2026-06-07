using WebStoreApi.DTOs.ImageDTOs;

namespace WebStoreApi.Services.Interfaces;

public interface IImageService
{
    Task<ImageResponseDto> AddAsync(byte[] imageData);
    Task<ImageResponseDto> ReplaceAsync(Guid id, byte[] newImageData);
    Task<bool> DeleteAsync(Guid id);
    Task<byte[]> GetByProductIdAsync(int id);
    Task<byte[]> GetByIdAsync(Guid id);
}