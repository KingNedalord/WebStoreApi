namespace WebStoreApi.Models;

public class Image
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public byte[] ImageData { get; set; } = [];
    
    public Product? Product { get; set; }
}