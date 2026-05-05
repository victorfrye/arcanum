using System.Diagnostics;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

using OpenTelemetry.Trace;

using VictorFrye.Arcanum.Core.Tomes;

namespace VictorFrye.Arcanum.DataLoader;

public class DataLoaderWorker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime,
    ILogger<DataLoaderWorker> logger) : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
    private static readonly ActivitySource s_activitySource = new(ActivitySourceName);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var activity = s_activitySource.StartActivity("Migrating database", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TomesDbContext>();

            await MigrateAsync(db, stoppingToken);
            await SeedAsync(db, stoppingToken);
        }
        catch (Exception ex)
        {
            activity?.AddException(ex);
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }

    private async Task MigrateAsync(TomesDbContext db, CancellationToken stoppingToken)
    {
        logger.LogInformation("Applying EF Core migrations...");

        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await db.Database.MigrateAsync(stoppingToken);
        });

        logger.LogInformation("Migrations applied successfully.");
    }

    private async Task SeedAsync(TomesDbContext db, CancellationToken stoppingToken)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(stoppingToken);

            if (await db.Tomes.AnyAsync(stoppingToken))
            {
                logger.LogInformation("Database already seeded. Skipping.");
                return;
            }

            logger.LogInformation("Seeding The Arcanum with forbidden knowledge...");

            db.Tomes.AddRange(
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

            await db.SaveChangesAsync(stoppingToken);
            await transaction.CommitAsync(stoppingToken);

            logger.LogInformation("Seeding complete. The Arcanum awakens.");
        });
    }
}
