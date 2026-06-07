namespace WebStoreApi.DTOs.ProductDTOs;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int AvailableStock { get; set; }
    public DateOnly LastUpdateDate { get; set; }

    public int SupplierId { get; set; }
    public Guid? ImageId { get; set; }
}