using Microsoft.EntityFrameworkCore;

using VictorFrye.Arcanum.Core.Data;
using VictorFrye.Arcanum.Core.Entities;

namespace VictorFrye.Arcanum.DataLoader;

public class SeedWorker(IServiceProvider serviceProvider, ILogger<SeedWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TomesDbContext>();

        if (await dbContext.Tomes.AnyAsync(stoppingToken))
        {
            logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        logger.LogInformation("Seeding The Arcanum with forbidden knowledge...");

        dbContext.Tomes.AddRange(
            new Tome
            {
                Title = "Grimoire of the Void",
                Type = TomeType.Spellbook,
                Description = "A tome of forbidden incantations drawn from the space between worlds.",
                Spells =
                [
                    new Spell { Name = "Void Rift", Incantation = "Aperio nihilum" },
                    new Spell { Name = "Shadow Bind", Incantation = "Vincula obscura" }
                ]
            },
            new Tome
            {
                Title = "Bestiary of the Deep",
                Type = TomeType.Bestiary,
                Description = "A catalog of eldritch horrors that lurk beneath the surface of reality.",
                Creatures =
                [
                    new Creature { Name = "Voidstalker", ThreatLevel = 9 },
                    new Creature { Name = "Tenebrous Wraith", ThreatLevel = 7 }
                ]
            },
            new Tome
            {
                Title = "Logbook of Lost Relics",
                Type = TomeType.Logbook,
                Description = "A registry of cursed artifacts collected by The Arcanum over centuries.",
                Artifacts =
                [
                    new Artifact { Name = "Obsidian Chalice", CursedLevel = 5 },
                    new Artifact { Name = "The Whispering Locket", CursedLevel = 8 }
                ]
            }
        );

        await dbContext.SaveChangesAsync(stoppingToken);

        logger.LogInformation("Seeding complete. The Arcanum awakens.");
    }
}
