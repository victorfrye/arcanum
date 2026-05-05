using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VictorFrye.Arcanum.Core.Tomes;

public class TomesDbContextFactory : IDesignTimeDbContextFactory<TomesDbContext>
{
    public TomesDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__arcanum-db")
            ?? "Host=localhost;Database=arcanum;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<TomesDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new TomesDbContext(options);
    }
}
