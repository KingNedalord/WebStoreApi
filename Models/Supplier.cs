namespace WebStoreApi.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public int AddressId { get; set; }
    
    public Address? Address { get; set; }
    public ICollection<Product> Products { get; set; } = [];
}