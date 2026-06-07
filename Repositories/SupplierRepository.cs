using Microsoft.EntityFrameworkCore;
using WebStoreApi.Data;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;

namespace WebStoreApi.Repositories;

public class SupplierRepository :  ISupplierRepository
{
    private WebStoreContext _context;
    
    public SupplierRepository(WebStoreContext context)
    {
        this._context = context;
    }

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<Supplier> UpdateAddressAsync(int supplierId, int addressId)
    {
        var supplier = await _context.Suppliers.FindAsync(supplierId);
        if (supplier is null)
        {
            throw new KeyNotFoundException($"Supplier with id {supplierId} not found.");
        }

        var addressExists = await _context.Addresses.AnyAsync(a => a.Id == addressId);
        if (!addressExists)
        {
            throw new KeyNotFoundException($"Address with id {addressId} not found.");
        }

        supplier.AddressId = addressId;
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            throw new KeyNotFoundException($"Supplier with id {id} not found.");
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync(int? limit, int? offset)
    {
        var query = _context.Suppliers.AsQueryable();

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

    public async Task<Supplier> GetByIdAsync(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            throw new KeyNotFoundException($"Supplier with id {id} not found.");
        }

        return supplier;
    }
}