var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/api/a/data", () =>
{
    return Results.Ok(new
    {
        Service = "A",
        Message = "Hello from Backend A",
        Timestamp = DateTime.UtcNow
    });
});

app.Run("http://localhost:5001");
