using Microsoft.AspNetCore.Mvc;
using WebStoreApi.DTOs.ProductDTOs;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;
    
    public ProductController(IProductService service)
    {
        _service = service;
    }

    /// <summary>Gets a product by ID.</summary>
    /// <param name="id">Product ID</param>
    /// <response code="200">Product returned</response>
    /// <response code="404">Product not found</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute]int id)
    {
        var response = await _service.GetByIdAsync(id);
        return Ok(response);
    }

    /// <summary>Gets all available products with optional pagination.</summary>
    /// <param name="limit">Maximum number of results to return</param>
    /// <param name="offset">Number of results to skip</param>
    /// <response code="200">List of products returned</response>
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAllAvailableAsync([FromQuery]int? limit, [FromQuery]int? offset)
    {
        var response = await _service.GetAllAvailableAsync(limit, offset);
        return Ok(response);
    }

    /// <summary>Creates a new product.</summary>
    /// <param name="productDto">Product creation payload</param>
    /// <response code="201">Product created successfully</response>
    /// <response code="400">Validation failed</response>
    [HttpPost]
    public async Task<IActionResult> AddClient([FromBody]CreateProductDto productDto)
    {
        var response = await _service.AddAsync(productDto);
        return Created(string.Empty, response);
    }

    /// <summary>Decreases the stock of a product.</summary>
    /// <param name="id">Product ID</param>
    /// <param name="decreaseAmount">Amount to decrease stock by</param>
    /// <response code="200">Stock decreased successfully</response>
    /// <response code="400">Invalid decrease amount</response>
    /// <response code="404">Product not found</response>
    [HttpPatch("{id}/decreaseStock")]
    public async Task<IActionResult> DecreaseStockAsync([FromRoute]int id, [FromQuery]int decreaseAmount)
    {
        var response = await _service.DecreaseStockAsync(id, decreaseAmount); 
        return Ok(response);
    }

    /// <summary>Updates the image associated with a product.</summary>
    /// <param name="id">Product ID</param>
    /// <param name="imageId">Image ID to associate</param>
    /// <response code="200">Image updated successfully</response>
    /// <response code="404">Product or image not found</response>
    [HttpPatch("{id}/updateImage")]
    public async Task<IActionResult> UpdateImageAsync([FromRoute]int id, [FromBody]Guid imageId)
    {
        var response = await _service.UpdateImageAsync(id, imageId);
        return Ok(response);
    }
}