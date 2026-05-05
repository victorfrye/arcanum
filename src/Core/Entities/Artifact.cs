namespace VictorFrye.Arcanum.Core.Entities;

public class Artifact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int CursedLevel { get; set; }

    public Guid TomeId { get; set; }
    public Tome Tome { get; set; } = null!;
}
