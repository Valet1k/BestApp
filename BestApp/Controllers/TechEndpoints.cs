using Microsoft.EntityFrameworkCore;
using BestApp.Data;
using BestApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace BestApp.Controllers;

public static class TechEndpoints
{
    public static void MapTechEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Tech").WithTags(nameof(Tech));

        group.MapGet("/", async (RemontNewContext db) =>
        {
            return await db.Teches.ToListAsync();
        })
        .WithName("GetAllTeches")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Tech>, NotFound>> (int techid, RemontNewContext db) =>
        {
            return await db.Teches.AsNoTracking()
                .FirstOrDefaultAsync(model => model.TechId == techid)
                is Tech model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetTechById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int techid, CreateTech tech, RemontNewContext db) =>
        {
            var affected = await db.Teches
                .Where(model => model.TechId == techid)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.ClimateTechModel, tech.ClimateTechModel)
                    .SetProperty(m => m.TechTypeId, tech.TechTypeId)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateTech")
        .WithOpenApi();

        group.MapPost("/", async (CreateTech createTech, RemontNewContext db) =>
        {

            Tech tech = new Tech
            {
                ClimateTechModel = createTech.ClimateTechModel,
                TechTypeId = createTech.TechTypeId,
            };

            db.Teches.Add(tech);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Tech/{tech.TechId}",tech);
        })
        .WithName("CreateTech")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int techid, RemontNewContext db) =>
        {
            var affected = await db.Teches
                .Where(model => model.TechId == techid)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteTech")
        .WithOpenApi();
    }
}
