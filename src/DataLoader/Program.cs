using VictorFrye.Arcanum.Core.DependencyInjection;
using VictorFrye.Arcanum.DataLoader;
using VictorFrye.Arcanum.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("arcanum-db")
    ?? "Host=localhost;Database=arcanum;Username=postgres;Password=postgres";

builder.Services.AddArcanumCore(connectionString);
builder.Services.AddHostedService<MigrationWorker>();
builder.Services.AddHostedService<SeedWorker>();

var host = builder.Build();
host.Run();
