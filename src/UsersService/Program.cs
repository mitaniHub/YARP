var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "users-service", status = "ok" }));

app.MapGet("/api/users", () =>
{
    var users = new[]
    {
        new { id = "usr_001", name = "Ada Lovelace" },
        new { id = "usr_002", name = "Alan Turing" }
    };

    return Results.Ok(users);
});

app.MapGet("/api/users/{id}", (string id) =>
{
    var user = new { id, name = "Ada Lovelace" };
    return Results.Ok(user);
});

app.Run();
