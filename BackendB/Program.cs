var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGet("/api/b/data", () =>
{
    return Results.Ok(new
    {
        Service = "B",
        Message = "Hello from Backend B",
        Timestamp = DateTime.UtcNow
    });
});

app.Run("http://localhost:5002");
