using System.ComponentModel.DataAnnotations;

namespace VictorFrye.Arcanum.Core.Tomes;

public record Tome
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public TomeType Type { get; set; }

    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Spell> Spells { get; set; } = [];
    public ICollection<Creature> Creatures { get; set; } = [];
    public ICollection<Artifact> Artifacts { get; set; } = [];
    public ICollection<Lore> Lores { get; set; } = [];
}
