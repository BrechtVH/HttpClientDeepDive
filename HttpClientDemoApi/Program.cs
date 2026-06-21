var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/slow", async () =>
{
    await Task.Delay(200); // simulate latency
    return Results.Ok($"OK {DateTime.UtcNow:O}");
});

app.Run();