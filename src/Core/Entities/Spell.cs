namespace VictorFrye.Arcanum.Core.Entities;

public class Spell
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Incantation { get; set; } = string.Empty;

    public Guid TomeId { get; set; }
    public Tome Tome { get; set; } = null!;
}
