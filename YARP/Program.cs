using Polly.Extensions.Http;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add YARP reverse proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// POLLY POLICIES
IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() =>
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(new[]
        {
            TimeSpan.FromMilliseconds(200),
            TimeSpan.FromMilliseconds(500),
            TimeSpan.FromSeconds(1)
        });

IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy() =>
    HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(2, TimeSpan.FromSeconds(10));

// HTTP CLIENT A
builder.Services.AddHttpClient("A", client =>
{
    client.BaseAddress = new Uri("http://localhost:5001/");
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy());

// HTTP CLIENT B
builder.Services.AddHttpClient("B", client =>
{
    client.BaseAddress = new Uri("http://localhost:5002/");
})
.AddPolicyHandler(GetRetryPolicy())
.AddPolicyHandler(GetCircuitBreakerPolicy());

builder.Services.AddHttpClient();

var app = builder.Build();

app.MapGet("/api/c/data", () =>
{
    return Results.Ok(new
    {
        Service = "C",
        Message = "Hello from Backend YARP",
        Timestamp = DateTime.UtcNow
    });
});

// Aggregated endpoint
app.MapGet("/api/c/aggregate", async (IHttpClientFactory httpFactory) =>
{
    var clientA = httpFactory.CreateClient("A");
    var clientB = httpFactory.CreateClient("B");

    var aTask = clientA.GetFromJsonAsync<object>("/api/a/data");
    var bTask = clientB.GetFromJsonAsync<object>("/api/b/data");

    await Task.WhenAll(aTask, bTask);

    return Results.Ok(new
    {
        Service = "C",
        Message = "Aggregated data from A and B from YARP",
        A = aTask.Result,
        B = bTask.Result,
        Timestamp = DateTime.UtcNow
    });
});

// Proxy
app.MapReverseProxy();

app.Run("http://localhost:5003");
