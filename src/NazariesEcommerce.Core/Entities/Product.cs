using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class Product : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string SKU { get; set; } = string.Empty;

    [Required]
    public decimal Price { get; set; }

    public decimal? CompareAtPrice { get; set; }

    [Required]
    public int StockQuantity { get; set; }

    public int? MinStockLevel { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(100)]
    public string? Brand { get; set; }

    [MaxLength(50)]
    public string? Color { get; set; }

    [MaxLength(50)]
    public string? Size { get; set; }

    [MaxLength(100)]
    public string? Weight { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public int CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;

    public int SupplierId { get; set; }
    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    public virtual ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
}
