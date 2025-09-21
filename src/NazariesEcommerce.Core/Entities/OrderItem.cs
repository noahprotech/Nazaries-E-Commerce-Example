using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public virtual Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    [Required]
    public int Quantity { get; set; }

    [Required]
    public decimal UnitPrice { get; set; }

    [Required]
    public decimal TotalPrice { get; set; }

    [MaxLength(200)]
    public string? ProductSnapshot { get; set; }
}
