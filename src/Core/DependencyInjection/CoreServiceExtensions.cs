using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using VictorFrye.Arcanum.Core.Data;

namespace VictorFrye.Arcanum.Core.DependencyInjection;

public static class CoreServiceExtensions
{
    public static IServiceCollection AddArcanumCore(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TomesDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}
