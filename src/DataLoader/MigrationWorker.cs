using Microsoft.EntityFrameworkCore;

using VictorFrye.Arcanum.Core.Tomes;

namespace VictorFrye.Arcanum.DataLoader;

public class MigrationWorker(IServiceProvider serviceProvider, ILogger<MigrationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Applying EF Core migrations...");

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TomesDbContext>();

        await dbContext.Database.MigrateAsync(stoppingToken);

        logger.LogInformation("Migrations applied successfully.");
    }
}
