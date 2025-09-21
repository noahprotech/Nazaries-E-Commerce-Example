using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class ProductReview : BaseEntity
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public bool IsVerified { get; set; } = false;

    public bool IsApproved { get; set; } = false;
}
