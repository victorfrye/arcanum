using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VictorFrye.Arcanum.Core.Tomes;

public record Spell
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Incantation { get; set; } = string.Empty;

    public Guid TomeId { get; set; }

    [ForeignKey(nameof(TomeId))]
    public Tome Tome { get; set; } = null!;
}
