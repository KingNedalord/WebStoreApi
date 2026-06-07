using AutoMapper;
using WebStoreApi.DTOs.SupplierDTOs;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;
    private readonly IMapper _mapper;

    public SupplierService(ISupplierRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SupplierResponseDto> AddAsync(CreateSupplierDto dto)
    {
        if (dto.AddressId == 0 == dto.Address is null)
        {
            throw new ArgumentException("Either AddressId or Address must be provided.");
        }
 
        var supplier = _mapper.Map<Supplier>(dto);
        if (dto.AddressId is not null)
        {
            supplier.AddressId = dto.AddressId.Value;
        }
        else
        {
            supplier.Address = _mapper.Map<Address>(dto.Address);
        }

        var newSupplier = await _repository.AddAsync(supplier);
        return _mapper.Map<SupplierResponseDto>(newSupplier);
    }

    public async Task<SupplierResponseDto> UpdateAddressAsync(int supplierId, int addressId)
    {
        var supplier = await _repository.UpdateAddressAsync(supplierId, addressId);
        return _mapper.Map<SupplierResponseDto>(supplier);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<SupplierResponseDto>> GetAllAsync(int? limit, int? offset)
    {
        var suppliers = await _repository.GetAllAsync(limit, offset);
        return _mapper.Map<IEnumerable<SupplierResponseDto>>(suppliers);
    }

    public async Task<SupplierResponseDto> GetByIdAsync(int id)
    {
        var supplier = await _repository.GetByIdAsync(id);
        return _mapper.Map<SupplierResponseDto>(supplier);
    }
}