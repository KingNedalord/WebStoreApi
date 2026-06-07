using WebStoreApi.DTOs.AddressDTOs;
using WebStoreApi.DTOs.ClientDTOs;

namespace WebStoreApi.Services.Interfaces;

public interface IClientService
{
    Task<ClientResponseDto> AddAsync(CreateClientDto dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ClientResponseDto>> GetByNameAsync(string? firstname, string? lastname);
    Task<IEnumerable<ClientResponseDto>> GetAllAsync(int? limit, int? offset);
    Task<ClientResponseDto> UpdateAddressAsync(int clientId, int dto);
}