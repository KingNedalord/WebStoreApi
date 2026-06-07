using WebStoreApi.Models;

namespace WebStoreApi.Repositories.Interfaces;

public interface ISupplierRepository
{
    Task<Supplier> AddAsync(Supplier supplier);
    Task<Supplier> UpdateAddressAsync(int supplierId, int addressId);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Supplier>> GetAllAsync(int? limit, int? offset);
    Task<Supplier> GetByIdAsync(int id);
}