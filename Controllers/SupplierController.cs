using Microsoft.AspNetCore.Mvc;
using WebStoreApi.DTOs.SupplierDTOs;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _service;
    
    public SupplierController(ISupplierService service)
    {
        _service = service;
    }

    /// <summary>Gets a supplier by ID.</summary>
    /// <param name="id">Supplier ID</param>
    /// <response code="200">Supplier returned</response>
    /// <response code="404">Supplier not found</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute]int id)
    {
        var response = await _service.GetByIdAsync(id);
        return Ok(response);
    }

    /// <summary>Gets all suppliers with optional pagination.</summary>
    /// <param name="limit">Maximum number of results to return</param>
    /// <param name="offset">Number of results to skip</param>
    /// <response code="200">List of suppliers returned</response>
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllAsync([FromQuery]int? limit, [FromQuery]int? offset)
    {
        var response = await _service.GetAllAsync(limit, offset);
        return Ok(response);
    }

    /// <summary>Creates a new supplier.</summary>
    /// <param name="supplierDto">Supplier creation payload</param>
    /// <response code="201">Supplier created successfully</response>
    /// <response code="400">Validation failed</response>
    [HttpPost]
    public async Task<IActionResult> AddClient([FromBody]CreateSupplierDto supplierDto)
    {
        var response = await _service.AddAsync(supplierDto);
        return Created(string.Empty, response);
    }

    /// <summary>Deletes a supplier by ID.</summary>
    /// <param name="id">Supplier ID</param>
    /// <response code="204">Supplier deleted successfully</response>
    /// <response code="404">Supplier not found</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync([FromRoute]int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Updates the address of a supplier.</summary>
    /// <param name="supplierId">Supplier ID</param>
    /// <param name="addressId">New address ID</param>
    /// <response code="200">Address updated successfully</response>
    /// <response code="404">Supplier or address not found</response>
    [HttpPatch("{supplierId}/updateAddress")]
    public async Task<IActionResult> UpdateAddressAsync([FromRoute]int supplierId, [FromQuery]int addressId)
    {
        var response = await _service.UpdateAddressAsync(supplierId, addressId);
        return Ok(response);
    }
}