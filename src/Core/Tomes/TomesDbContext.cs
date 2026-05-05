using Microsoft.EntityFrameworkCore;

namespace VictorFrye.Arcanum.Core.Tomes;

public class TomesDbContext(DbContextOptions<TomesDbContext> options) : DbContext(options)
{
    public DbSet<Tome> Tomes => Set<Tome>();
    public DbSet<Spell> Spells => Set<Spell>();
    public DbSet<Creature> Creatures => Set<Creature>();
    public DbSet<Artifact> Artifacts => Set<Artifact>();
    public DbSet<Lore> Lores => Set<Lore>();
}
