using AutoMapper;
using WebStoreApi.DTOs.ClientDTOs;
using WebStoreApi.Models;
using WebStoreApi.Repositories.Interfaces;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _repository;
    private readonly IMapper _mapper;

    public ClientService(IClientRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ClientResponseDto> AddAsync(CreateClientDto dto)
    {
        // == used to check if both are null or both are not null(this case should throw an exception)
        if (dto.AddressId == 0 == dto.Address is null)
        {
            throw new ArgumentException("Either AddressId or Address must be provided. But not both.");
        }

        var client = _mapper.Map<Client>(dto);
        if (dto.AddressId is not null)
        {
            client.AddressId = dto.AddressId.Value;
        }
        else
        {
            client.Address = _mapper.Map<Address>(dto.Address);
        }

        var newClient = await _repository.AddAsync(client);
        return _mapper.Map<ClientResponseDto>(newClient);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
    
    public async Task<IEnumerable<ClientResponseDto>> GetByNameAsync(string? firstname, string? lastname)
    {
        var clients = await _repository.GetByNameAsync(firstname, lastname);
        return _mapper.Map<IEnumerable<ClientResponseDto>>(clients);
    }

    public async Task<IEnumerable<ClientResponseDto>> GetAllAsync(int? limit, int? offset)
    {
        var clients = await _repository.GetAllAsync(limit, offset);
        return _mapper.Map<IEnumerable<ClientResponseDto>>(clients);
    }

    public async Task<ClientResponseDto> UpdateAddressAsync(int clientId, int addressId)
    {
        var client = await _repository.UpdateAddressAsync(clientId, addressId);
        return _mapper.Map<ClientResponseDto>(client);
    }
}