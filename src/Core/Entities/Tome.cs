namespace VictorFrye.Arcanum.Core.Entities;

public class Tome
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public TomeType Type { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Spell> Spells { get; set; } = [];
    public ICollection<Creature> Creatures { get; set; } = [];
    public ICollection<Artifact> Artifacts { get; set; } = [];
}
