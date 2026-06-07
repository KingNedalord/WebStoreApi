using Microsoft.AspNetCore.Mvc;
using WebStoreApi.DTOs.ClientDTOs;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _service;
    
    public ClientController(IClientService service)
    {
        _service = service;
    }

    /// <summary>Gets a client by firstname and/or lastName.</summary>
    /// <param name="firstName">Firstname of a client</param>
    /// <param name="lastName">Lastname of a client</param>
    /// <response code="200">Client found</response>
    /// <response code="404">Client not found</response>
    [HttpGet]
    public async Task<IActionResult> GetByName([FromQuery]string? firstName, [FromQuery]string? lastName)
    {
        var response = await _service.GetByNameAsync(firstName, lastName);
        return Ok(response);
    }

    /// <summary>Gets all clients.</summary>
    /// <param name="limit">Clients by page</param>
    /// <param name="offset">Number of clients to skip</param>
    /// <response code="200">Clients found</response>
    /// <response code="404">Clients not found</response>
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllClients([FromQuery]int? limit, [FromQuery]int? offset)
    {
        var response = await _service.GetAllAsync(limit, offset);
        return Ok(response);
    }

    /// <summary>Creates a new client. </summary>
    /// <param name="dto">Client creation payload</param>
    /// <response code="200">Client created successfully</response>
    /// <response code="400">Validation failed</response>
    [HttpPost]
    public async Task<IActionResult> AddClient([FromBody]CreateClientDto dto)
    {
        var response = await _service.AddAsync(dto);
        return Created(string.Empty, response);
    }

    /// <summary>Deletes a client.</summary>
    /// <param name="id">ID of client to delete</param>
    /// <response code="204">Client deleted</response>
    /// <response code="404">Client not found</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient([FromRoute]int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Changes address of a client.</summary>
    /// <param name="clientId">ID of a client</param>
    /// <param name="addressId">ID of new address</param>
    /// <response code="200">Client address changed</response>
    /// <response code="404">Client or address not found</response>
    [HttpPatch("{clientId}/updateAddress")]
    public async Task<IActionResult> UpdateAddress([FromRoute]int clientId,[FromQuery]int addressId)
    {
        var response = await _service.UpdateAddressAsync(clientId, addressId);
        return Ok(response);
    }
}