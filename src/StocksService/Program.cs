var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { service = "stocks-service", status = "ok" }));

app.MapGet("/api/stocks", () =>
{
    var stocks = new[]
    {
        new { sku = "sku_001", available = 42 },
        new { sku = "sku_002", available = 0 }
    };

    return Results.Ok(stocks);
});

app.MapGet("/api/stocks/{sku}", (string sku) =>
{
    var stock = new { sku, available = 42 };
    return Results.Ok(stock);
});

app.Run();
