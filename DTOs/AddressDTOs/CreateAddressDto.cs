using System.ComponentModel.DataAnnotations;

namespace WebStoreApi.DTOs.AddressDTOs;

public class CreateAddressDto
{
    [Required]
    [MaxLength(50)]
    public string Country { get; set; }

    [Required]
    [MaxLength(50)]
    public string City { get; set; }

    [Required]
    [MaxLength(50)]
    public string Street { get; set; }
}