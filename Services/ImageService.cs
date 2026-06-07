using AutoMapper;
using WebStoreApi.DTOs.ImageDTOs;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Services;

public class ImageService : IImageService
{
    private readonly IImageRepository _repository;
    private readonly IMapper _mapper;

    public ImageService(IImageRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
 
    public async Task<ImageResponseDto> AddAsync(byte[] imageData)
    {
        var image = new Image()
        {
            ImageData = imageData,
        };

        var newImage = await _repository.AddAsync(image);
        return _mapper.Map<ImageResponseDto>(newImage);
    }

    public async Task<ImageResponseDto> ReplaceAsync(Guid id, byte[] newImageData)
    {
        var image = await _repository.ReplaceAsync(id, newImageData);
        return _mapper.Map<ImageResponseDto>(image);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<byte[]> GetByProductIdAsync(int id)
    {
        var image = await _repository.GetByProductIdAsync(id);
        if (image is null)
        {
            throw new KeyNotFoundException($"Image with id {id} not found.");
        }

        return image.ImageData;
    }

    public async Task<byte[]> GetByIdAsync(Guid id)
    {
        var image = await _repository.GetByIdAsync(id);
        return image.ImageData;
    }
}