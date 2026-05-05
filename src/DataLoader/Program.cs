using VictorFrye.Arcanum.Core.Tomes;
using VictorFrye.Arcanum.DataLoader;
using VictorFrye.Arcanum.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(DataLoaderWorker.ActivitySourceName));

builder.AddNpgsqlDbContext<TomesDbContext>("arcanum-db");
builder.Services.AddHostedService<DataLoaderWorker>();

var host = builder.Build();
await host.RunAsync();
