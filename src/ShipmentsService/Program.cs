var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "shipments-service", status = "ok" }));

app.MapGet("/api/shipments", () =>
{
    var shipments = new[]
    {
        new { id = "shp_001", status = "in_transit", eta = (DateTimeOffset?)DateTimeOffset.UtcNow.AddDays(2) },
        new { id = "shp_002", status = "delivered", eta = (DateTimeOffset?)null }
    };

    return Results.Ok(shipments);
});

app.MapGet("/api/shipments/{id}", (string id) =>
{
    var shipment = new { id, status = "in_transit", eta = DateTimeOffset.UtcNow.AddDays(2) };
    return Results.Ok(shipment);
});

app.Run();
