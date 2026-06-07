namespace WebStoreApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AvailableStock { get; set; }
    public DateOnly LastUpdateDate { get; set; }

    public Guid? ImageId { get; set; }
    public int SupplierId { get; set; }
    
    public Image? Image { get; set; }
    public Supplier? Supplier { get; set; }
}