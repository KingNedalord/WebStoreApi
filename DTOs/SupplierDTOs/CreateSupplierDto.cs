using System.ComponentModel.DataAnnotations;
using WebStoreApi.DTOs.AddressDTOs;

namespace WebStoreApi.DTOs.SupplierDTOs;

public class CreateSupplierDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    [Required]
    [MaxLength(50)]
    public string PhoneNumber { get; set; }

    public int? AddressId { get; set; }
    public CreateAddressDto? Address { get; set; }
}