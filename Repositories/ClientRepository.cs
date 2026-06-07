using Microsoft.EntityFrameworkCore;
using WebStoreApi.Data;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;

namespace WebStoreApi.Repositories;

public class ClientRepository : IClientRepository
{
    private WebStoreContext _context;
    
    public ClientRepository(WebStoreContext context)
    {
        this._context = context;
    }

    public async Task<Client> AddAsync(Client client)
    {
        await _context.Clients.AddAsync(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            throw new KeyNotFoundException($"Client with id {id} not found.");
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Client>> GetByNameAsync(string? firstname, string? lastname)
    {
        var clients = _context.Clients.AsQueryable();

        if (firstname is not null)
        {
            clients = clients.Where(c => c.Firstname == firstname);
        }

        if (lastname is not null)
        {
            clients = clients.Where(c => c.Lastname == lastname);
        }
        
        return await clients.ToListAsync();
    }

    public async Task<IEnumerable<Client>> GetAllAsync(int? limit, int? offset)
    {
        var query = _context.Clients.AsQueryable();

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

    public async Task<Client> UpdateAddressAsync(int clientId, int addressId)
    {
        var client = await _context.Clients.FindAsync(clientId);
        if (client is null)
        {
            throw new KeyNotFoundException($"Client with id {clientId} not found.");
        }
        
        var addressExists = await _context.Addresses.AnyAsync(a => a.Id == addressId);
        if (!addressExists)
        {
            throw new KeyNotFoundException($"Address with id {addressId} not found.");
        }

        client.AddressId = addressId;
        await _context.SaveChangesAsync();
        return client;
    }
}