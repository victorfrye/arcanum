using VictorFrye.Arcanum.Core.Tomes;
using VictorFrye.Arcanum.DataLoader;
using VictorFrye.Arcanum.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.AddNpgsqlDbContext<TomesDbContext>("arcanum-db");
builder.Services.AddHostedService<MigrationWorker>();
builder.Services.AddHostedService<SeedWorker>();

var host = builder.Build();
host.Run();
