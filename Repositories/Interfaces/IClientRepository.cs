using WebStoreApi.Models;

namespace WebStoreApi.Repositories.Interfaces;
public interface IClientRepository
{
    Task<Client> AddAsync(Client client);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Client>> GetByNameAsync(string? firstname, string? lastname);
    Task<IEnumerable<Client>> GetAllAsync(int? limit, int? offset);
    Task<Client> UpdateAddressAsync(int clientId, int addressId);
}