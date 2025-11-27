using Microsoft.EntityFrameworkCore;
using BestApp.Data;
using BestApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
namespace BestApp.Controllers;

public static class UserEndpoints
{
    public static void MapUserEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/User").WithTags(nameof(User));

        group.MapGet("/", async (RemontNewContext db) =>
        {
            return await db.Users.ToListAsync();
        })
        .WithName("GetAllUsers")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<User>, NotFound>> (int userid, RemontNewContext db) =>
        {
            return await db.Users.AsNoTracking()
                .FirstOrDefaultAsync(model => model.UserId == userid)
                is User model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetUserById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int userid, CreateUser user, RemontNewContext db) =>
        {
            var affected = await db.Users
                .Where(model => model.UserId == userid)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Surname, user.Surname)
                    .SetProperty(m => m.Name, user.Name)
                    .SetProperty(m => m.Patronymic, user.Patronymic)
                    .SetProperty(m => m.Phone, user.Phone)
                    .SetProperty(m => m.Login, user.Login)
                    .SetProperty(m => m.Password, user.Password)
                    .SetProperty(m => m.UserTypeId, user.UserTypeId)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateUser")
        .WithOpenApi();

        group.MapPost("/", async (CreateUser createUser, RemontNewContext db) =>
        {
            User user = new User
            {
                Surname = createUser.Surname,
                Name = createUser.Name,
                Patronymic = createUser.Patronymic,
                Phone = createUser.Phone,
                Login = createUser.Login,
                Password = createUser.Password,
                UserTypeId = createUser.UserTypeId
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/User/{user.UserId}",user);
        })
        .WithName("CreateUser")
        .WithOpenApi();


        group.MapPost("/login", async Task<IResult> (LoginUser loginUser, RemontNewContext db) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Login == loginUser.Login);
            if (user == null)
                return TypedResults.NotFound("Пользователь не найден");

            bool passwordValid = (user.Password == loginUser.Password);
            if (!passwordValid)
                return TypedResults.Unauthorized();

            return TypedResults.Ok(user);
        })
        .WithName("LoginUser")
        .WithOpenApi();


        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int userid, RemontNewContext db) =>
        {
            var affected = await db.Users
                .Where(model => model.UserId == userid)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteUser")
        .WithOpenApi();
    }
}
