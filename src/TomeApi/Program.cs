using VictorFrye.Arcanum.Core.Tomes;
using VictorFrye.Arcanum.ServiceDefaults;
using VictorFrye.Arcanum.TomeApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();

builder.AddNpgsqlDbContext<TomesDbContext>("arcanum-db");

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapTomesEndpoints();

app.Run();

public partial class Program { }
