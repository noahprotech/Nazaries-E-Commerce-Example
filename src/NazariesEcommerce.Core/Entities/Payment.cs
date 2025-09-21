using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class Payment : BaseEntity
{
    public int OrderId { get; set; }
    public virtual Order Order { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string TransactionId { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public PaymentMethod Method { get; set; }

    [Required]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [MaxLength(500)]
    public string? GatewayResponse { get; set; }

    public DateTime? ProcessedAt { get; set; }

    [MaxLength(200)]
    public string? FailureReason { get; set; }
}

public enum PaymentMethod
{
    CreditCard,
    DebitCard,
    PayPal,
    BankTransfer,
    CashOnDelivery
}

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Refunded,
    Cancelled
}
