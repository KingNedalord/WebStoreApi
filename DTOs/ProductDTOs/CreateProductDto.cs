using System.ComponentModel.DataAnnotations;
using WebStoreApi.DTOs.SupplierDTOs;

namespace WebStoreApi.DTOs.ProductDTOs;

public class CreateProductDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Price must be a positive number")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Price must be a positive number")]
    public int AvailableStock { get; set; }
    public int? SupplierId { get; set; }
    public CreateSupplierDto? Supplier { get; set; }
}