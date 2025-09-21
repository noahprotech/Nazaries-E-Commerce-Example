using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class ProductTag : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(7)]
    public string? Color { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
