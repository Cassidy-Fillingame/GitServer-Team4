using Application.Users;
using Domain;
using Domain.Users;
using Infrastructure;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Default")!);
builder.Services.AddScoped<UserService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

// Domain rule violations become 400 responses
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (DomainException ex)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        await ctx.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

// USER-01 / USER-02: role chosen at creation. No endpoint changes a role.
app.MapPost("/users", async (CreateUserRequest req, UserService svc) =>
{
    if (!Enum.TryParse<Role>(req.Role, true, out var role) || !Enum.IsDefined(role))
        return Results.BadRequest(new { error = "Role must be Student or Instructor." });

    var user = await svc.CreateUserAsync(req.Name, role);
    return Results.Created($"/users/{user.UserId}",
        new UserResponse(user.UserId, user.Name, user.Role.ToString()));
});

app.MapGet("/users/{id:guid}", async (Guid id, UserService svc) =>
{
    var user = await svc.GetUserAsync(id);
    return user is null
        ? Results.NotFound()
        : Results.Ok(new UserResponse(user.UserId, user.Name, user.Role.ToString()));
});

app.Run();

public record CreateUserRequest(string Name, string Role);
public record UserResponse(Guid UserId, string Name, string Role);
