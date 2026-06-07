using Microsoft.EntityFrameworkCore;
using WebStoreApi.Data;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;

namespace WebStoreApi.Repositories;

public class ImageRepository  : IImageRepository
{
    private WebStoreContext _context;
    
    public ImageRepository(WebStoreContext context)
    {
        this._context = context;
    }

    public async Task<Image> AddAsync(Image image)
    {
        await _context.Images.AddAsync(image);
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task<Image> ReplaceAsync(Guid id, byte[] newImageData)
    {
        var image = await _context.Images.FindAsync(id);
        if (image is null)
        {
            throw new KeyNotFoundException($"Image with id {id} not found.");
        }

        image.ImageData = newImageData;
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var image = await _context.Images.FindAsync(id);
        if (image is null)
        {
            throw new KeyNotFoundException($"Image with id {id} not found.");
        }

        _context.Images.Remove(image);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Image> GetByProductIdAsync(int productId)
    {
        var image = await _context.Products
            .Where(p => p.Id == productId)
            .Select(p => p.Image)
            .FirstOrDefaultAsync();
        if (image is null)
        {
            throw new KeyNotFoundException($"Image associated with product id {productId} not found.");
        }

        return image;
    }

    public async Task<Image> GetByIdAsync(Guid id)
    {
        var image = await _context.Images.FindAsync(id);
        if (image is null)
        {
            throw new KeyNotFoundException($"Image with id {id} not found.");
        }

        return image;
    }
}