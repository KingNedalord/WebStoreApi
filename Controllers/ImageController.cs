using Microsoft.AspNetCore.Mvc;
using WebStoreApi.Services.Interfaces;

namespace WebStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageController : ControllerBase
{
    private readonly IImageService _service;
    
    public ImageController(IImageService service)
    {
        _service = service;
    }

    /// <summary>Gets image metadata by product ID.</summary>
    /// <param name="id">Product ID</param>
    /// <response code="200">Image metadata returned</response>
    /// <response code="404">Product not found</response>
    [HttpGet("product/{id}")]
    public async Task<IActionResult> GetByProductAsync(int id)
    {
        var response = await _service.GetByProductIdAsync(id);
        return Ok(response);
    }

    /// <summary>Downloads image file by image ID.</summary>
    /// <param name="id">Image ID</param>
    /// <response code="200">Image file returned as octet-stream</response>
    /// <response code="404">Image not found</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var response = await _service.GetByIdAsync(id);
        return File(response, "application/octet-stream", $"{id}.jpg");
    }

    /// <summary>Uploads a new image.</summary>
    /// <param name="file">Image file to upload</param>
    /// <response code="201">Image created successfully</response>
    /// <response code="400">No file provided</response>
    [HttpPost]
    public async Task<IActionResult> AddImage(IFormFile file)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var imageData = ms.ToArray();
 
        var response = await _service.AddAsync(imageData);
        return Created(string.Empty, response);
    }

    /// <summary>Deletes an image by ID.</summary>
    /// <param name="id">Image ID</param>
    /// <response code="204">Image deleted successfully</response>
    /// <response code="404">Image not found</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteImageAsync(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Replaces an existing image with a new file.</summary>
    /// <param name="id">Image ID to replace</param>
    /// <param name="file">New image file</param>
    /// <response code="200">Image replaced successfully</response>
    /// <response code="404">Image not found</response>
    [HttpPatch("replace/{id}/updateImage")]
    public async Task<IActionResult> ReplaceImage([FromRoute]Guid id, IFormFile file)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var imageData = ms.ToArray();

        var response = await _service.ReplaceAsync(id, imageData);
        return Ok(response);
    }
}