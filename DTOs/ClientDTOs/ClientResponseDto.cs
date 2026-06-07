using WebStoreApi.Models;

namespace WebStoreApi.DTOs.ClientDTOs;

public class ClientResponseDto
{
    public int Id { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public DateOnly BirthDay { get; set; }
    public Gender Gender { get; set; }
    public DateTime RegisterDate { get; set; }

    public int AddressId { get; set; }
}