namespace WebStoreApi.Models;

public class Client
{
    public int Id { get; set; }
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public DateOnly BirthDay { get; set; }
    public Gender Gender { get; set; }
    public DateTime RegisterDate { get; set; } = DateTime.UtcNow;
    
    public int AddressId { get; set; }
    public Address? Address { get; set; }
}
public enum Gender
{
    Male,
    Female,
}