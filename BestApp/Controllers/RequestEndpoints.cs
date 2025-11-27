using Microsoft.EntityFrameworkCore;
using BestApp.Data;
using BestApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace BestApp.Controllers;

public static class RequestEndpoints
{
    public static void MapRequestEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Request").WithTags(nameof(Request));

        group.MapGet("/", async (RemontNewContext db) =>
        {
            var requestsWithRelations = await db.Requests
         .Include(r => r.Tech)             // подгружаем технику (Tech)
         .Include(r => r.RequestStatus)    // подгружаем статус заявки
         .Include(r => r.Master)           // подгружаем мастера (User)
         .Include(r => r.Client)           // подгружаем клиента (User)
         .ToListAsync();

            return requestsWithRelations;
        })
        .WithName("GetAllRequests")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Request>, NotFound>> (int requestid, RemontNewContext db) =>
        {
            return await db.Requests.AsNoTracking()
            .Include(r => r.Tech)             // подгружаем технику (Tech)
            .Include(r => r.RequestStatus)    // подгружаем статус заявки
            .Include(r => r.Master)           // подгружаем мастера (User)
            .Include(r => r.Client)
                .FirstOrDefaultAsync(model => model.RequestId == requestid)
                is Request model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetRequestById")
        .WithOpenApi();

        group.MapGet("/{userId}/requests", async Task<Results<Ok<List<Request>>, NotFound>> (int userId, RemontNewContext db) =>
        {
            var requests = await db.Requests.AsNoTracking()
                .Include(r => r.Tech)             // подгружаем технику (Tech)
                .Include(r => r.RequestStatus)    // подгружаем статус заявки
                .Include(r => r.Master)           // подгружаем мастера (User)
                .Include(r => r.Client)
                .Where(r => r.ClientId == userId)
                .ToListAsync();

            return requests.Count > 0
                ? TypedResults.Ok(requests)
                : TypedResults.NotFound();
        })
        .WithName("GetRequestsByUserId")
        .WithOpenApi();


        group.MapPut("/{requestid}", async Task<Results<Ok, NotFound>> (int requestid, CreateRequest request, RemontNewContext db) =>
        {
            var affected = await db.Requests
                .Where(model => model.RequestId == requestid)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.StartDate, request.StartDate)
                    .SetProperty(m => m.TechId, request.TechId)
                    .SetProperty(m => m.ProblemDescryption, request.ProblemDescryption)
                    .SetProperty(m => m.RequestStatusId, request.RequestStatusId)
                    .SetProperty(m => m.CompletionDate, request.CompletionDate)
                    .SetProperty(m => m.MasterId, request.MasterId)
                    .SetProperty(m => m.ClientId, request.ClientId)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateRequest")
        .WithOpenApi();

        group.MapPost("/", async (CreateRequest createRequest, RemontNewContext db) =>
        {
            Request request = new Request
            {
                StartDate = createRequest.StartDate,
                TechId = createRequest.TechId,
                ProblemDescryption = createRequest.ProblemDescryption,
                RequestStatusId = createRequest.RequestStatusId,
                CompletionDate = createRequest.CompletionDate,
                MasterId = createRequest.MasterId,
                ClientId = createRequest.ClientId,
            };

            db.Requests.Add(request);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Request/{request.RequestId}",request);
        })
        .WithName("CreateRequest")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int requestid, RemontNewContext db) =>
        {
            var affected = await db.Requests
                .Where(model => model.RequestId == requestid)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteRequest")
        .WithOpenApi();
    }
}
