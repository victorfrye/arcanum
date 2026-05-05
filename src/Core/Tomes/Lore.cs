using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VictorFrye.Arcanum.Core.Tomes;

public record Lore
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Era { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Region { get; set; }

    public Guid TomeId { get; set; }

    [ForeignKey(nameof(TomeId))]
    public Tome Tome { get; set; } = null!;
}
