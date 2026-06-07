using Microsoft.EntityFrameworkCore;
using WebStoreApi.Data;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;

namespace WebStoreApi.Repositories;

public class ProductRepository : IProductRepository
{
    private WebStoreContext _context;
    
    public ProductRepository(WebStoreContext context)
    {
        this._context = context;
    }
    
    public async Task<Product> AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> DecreaseStockAsync(int id, int amount)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id {id} not found.");
        }

        if (product.AvailableStock < amount)
        {
            throw new ArgumentException("Not enough available stock");
        }
        
        product.AvailableStock -= amount;
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id {id} not found.");
        }

        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAvailableAsync(int? limit, int? offset)
    {
        var query = _context.Products.AsQueryable();

        if (offset.HasValue)
        {
            query = query.Skip(offset.Value);
        }
        
        if (limit.HasValue)
        {
            query = query.Take(limit.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id {id} not found.");
        }
        
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Product> UpdateImageIdAsync(int productId, Guid imageId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id {productId} not found.");
        }

        if (product.ImageId != Guid.Empty)
        {
            var oldImage = await _context.Images.FindAsync(product.ImageId);
            if (oldImage is not null)
            {
                _context.Images.Remove(oldImage);
            }
        }
        
        product.ImageId = imageId;
        await _context.SaveChangesAsync();
        return product;
    }
}