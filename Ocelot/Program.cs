using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;
using Ocelot.Multiplexer;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddHttpClient();

// Aggregation
builder.Services
    .AddOcelot(builder.Configuration)
    .AddPolly()
    .AddSingletonDefinedAggregator<SimpleAggregator>();

var app = builder.Build();

app.MapGet("/api/c/data", () =>
{
    return Results.Ok(new
    {
        Service = "Gateway",
        Message = "Hello from Ocelot",
        Timestamp = DateTime.UtcNow
    });
});

app.UseRouting();

await app.UseOcelot();

app.Run("http://localhost:5004");
