using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class Address : BaseEntity
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Street { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Apartment { get; set; }

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string State { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    public bool IsDefault { get; set; } = false;

    public AddressType Type { get; set; } = AddressType.Shipping;
}

public enum AddressType
{
    Shipping,
    Billing,
    Both
}
