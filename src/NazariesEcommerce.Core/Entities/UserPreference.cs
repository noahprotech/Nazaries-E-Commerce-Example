using System.ComponentModel.DataAnnotations;

namespace NazariesEcommerce.Core.Entities;

public class UserPreference : BaseEntity
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Value { get; set; }

    public PreferenceType Type { get; set; } = PreferenceType.String;
}

public enum PreferenceType
{
    String,
    Number,
    Boolean,
    Json
}
