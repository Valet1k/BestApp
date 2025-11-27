using Microsoft.EntityFrameworkCore;
using BestApp.Data;
using BestApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace BestApp.Controllers;

public static class TechTypeEndpoints
{
    public static void MapTechTypeEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/TechType").WithTags(nameof(TechType));

        group.MapGet("/", async (RemontNewContext db) =>
        {
            return await db.TechTypes.ToListAsync();
        })
        .WithName("GetAllTechTypes")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<TechType>, NotFound>> (int techtypeid, RemontNewContext db) =>
        {
            return await db.TechTypes.AsNoTracking()
                .FirstOrDefaultAsync(model => model.TechTypeId == techtypeid)
                is TechType model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetTechTypeById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int techtypeid, TechType techType, RemontNewContext db) =>
        {
            var affected = await db.TechTypes
                .Where(model => model.TechTypeId == techtypeid)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.TechTypeId, techType.TechTypeId)
                    .SetProperty(m => m.ClimateTechType, techType.ClimateTechType)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateTechType")
        .WithOpenApi();

        group.MapPost("/", async (TechType techType, RemontNewContext db) =>
        {
            db.TechTypes.Add(techType);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/TechType/{techType.TechTypeId}",techType);
        })
        .WithName("CreateTechType")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int techtypeid, RemontNewContext db) =>
        {
            var affected = await db.TechTypes
                .Where(model => model.TechTypeId == techtypeid)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteTechType")
        .WithOpenApi();
    }
}
