using WebStoreApi.DTOs.AddressDTOs;
using WebStoreApi.DTOs.SupplierDTOs;

namespace WebStoreApi.Services.Interfaces;

public interface ISupplierService
{
    Task<SupplierResponseDto> AddAsync(CreateSupplierDto dto);
    Task<SupplierResponseDto> UpdateAddressAsync(int supplierId, int addressId);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<SupplierResponseDto>> GetAllAsync(int? limit, int? offset);
    Task<SupplierResponseDto> GetByIdAsync(int id);
}