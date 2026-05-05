using Microsoft.EntityFrameworkCore;

using VictorFrye.Arcanum.Core.Data;
using VictorFrye.Arcanum.Core.Entities;

namespace VictorFrye.Arcanum.TomeApi.Endpoints;

public static class TomesEndpoints
{
    public static IEndpointRouteBuilder MapTomesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tomes").WithTags("Tomes");

        group.MapGet("/", GetAllTomes);
        group.MapGet("/{id:guid}", GetTomeById);
        group.MapPost("/", CreateTome);
        group.MapPut("/{id:guid}", UpdateTome);
        group.MapDelete("/{id:guid}", DeleteTome);

        return app;
    }

    private static async Task<IResult> GetAllTomes(TomesDbContext db, CancellationToken ct)
    {
        var tomes = await db.Tomes.AsNoTracking().ToListAsync(ct);
        return Results.Ok(tomes);
    }

    private static async Task<IResult> GetTomeById(Guid id, TomesDbContext db, CancellationToken ct)
    {
        var tome = await db.Tomes.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return tome is null ? Results.NotFound() : Results.Ok(tome);
    }

    private static async Task<IResult> CreateTome(Tome tome, TomesDbContext db, CancellationToken ct)
    {
        tome.Id = Guid.NewGuid();
        tome.CreatedAt = DateTimeOffset.UtcNow;
        tome.UpdatedAt = DateTimeOffset.UtcNow;

        db.Tomes.Add(tome);
        await db.SaveChangesAsync(ct);

        return Results.Created($"/tomes/{tome.Id}", tome);
    }

    private static async Task<IResult> UpdateTome(Guid id, Tome updated, TomesDbContext db, CancellationToken ct)
    {
        var tome = await db.Tomes.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tome is null) return Results.NotFound();

        tome.Title = updated.Title;
        tome.Type = updated.Type;
        tome.Description = updated.Description;
        tome.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return Results.Ok(tome);
    }

    private static async Task<IResult> DeleteTome(Guid id, TomesDbContext db, CancellationToken ct)
    {
        var tome = await db.Tomes.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tome is null) return Results.NotFound();

        db.Tomes.Remove(tome);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
