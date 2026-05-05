using VictorFrye.Arcanum.Core.DependencyInjection;
using VictorFrye.Arcanum.ServiceDefaults;
using VictorFrye.Arcanum.TomeApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("arcanum-db")
    ?? "Host=localhost;Database=arcanum;Username=postgres;Password=postgres";

builder.Services.AddArcanumCore(connectionString);

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapTomesEndpoints();

app.Run();

public partial class Program { }
