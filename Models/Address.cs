namespace WebStoreApi.Models;

public class Address
{
    public int Id { get; set; }
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;

    public ICollection<Client> Clients { get; set; } = [];
    public ICollection<Supplier> Suppliers { get; set; } = [];
}