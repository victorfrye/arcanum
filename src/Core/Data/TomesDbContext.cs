using Microsoft.EntityFrameworkCore;

using VictorFrye.Arcanum.Core.Entities;

namespace VictorFrye.Arcanum.Core.Data;

public class TomesDbContext(DbContextOptions<TomesDbContext> options) : DbContext(options)
{
    public DbSet<Tome> Tomes => Set<Tome>();
    public DbSet<Spell> Spells => Set<Spell>();
    public DbSet<Creature> Creatures => Set<Creature>();
    public DbSet<Artifact> Artifacts => Set<Artifact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tome>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Type).IsRequired();
            entity.HasMany(t => t.Spells).WithOne(s => s.Tome).HasForeignKey(s => s.TomeId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(t => t.Creatures).WithOne(c => c.Tome).HasForeignKey(c => c.TomeId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(t => t.Artifacts).WithOne(a => a.Tome).HasForeignKey(a => a.TomeId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Spell>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Incantation).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Creature>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Artifact>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(200);
        });
    }
}
