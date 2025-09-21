using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class Order : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string OrderNumber { get; set; } = string.Empty;

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    public decimal SubTotal { get; set; }

    [Required]
    public decimal TaxAmount { get; set; }

    [Required]
    public decimal ShippingAmount { get; set; }

    [Required]
    public decimal TotalAmount { get; set; }

    [MaxLength(50)]
    public string? CouponCode { get; set; }

    public decimal? DiscountAmount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime? ShippedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public int? ShippingAddressId { get; set; }
    public virtual Address? ShippingAddress { get; set; }

    public int? BillingAddressId { get; set; }
    public virtual Address? BillingAddress { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Processing,
    Shipped,
    Delivered,
    Cancelled,
    Refunded
}
