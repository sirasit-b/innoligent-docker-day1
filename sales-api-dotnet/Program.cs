var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "1.0.0";
var sales = new List<Sale> { new(1, "Sensor A", 2, 1500m), new(2, "PLC Module", 1, 12900m) };

app.MapGet("/", () => new { app = "sales-api-dotnet", version, host = Environment.MachineName });
app.MapGet("/health", () => new { status = "ok" });
app.MapGet("/sales", () => sales);
app.MapPost("/sales", (Sale s) => { sales.Add(s with { Id = sales.Count + 1 }); return Results.Created($"/sales/{sales.Count}", sales[^1]); });
app.Run();

record Sale(int Id, string Product, int Qty, decimal Price);
