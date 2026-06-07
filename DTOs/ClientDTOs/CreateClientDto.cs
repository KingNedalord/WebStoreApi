using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using WebStoreApi.DTOs.AddressDTOs;
using WebStoreApi.Models;

namespace WebStoreApi.DTOs.ClientDTOs;

public class CreateClientDto
{
    
    [Required]
    [MaxLength(50)]
    public string Firstname { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Lastname { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDay { get; set; }

    public Gender Gender { get; set; }

    public int? AddressId { get; set; }
    
    [SwaggerSchema(Nullable = true)]
    public CreateAddressDto? Address { get; set; }
}