using Dotnet10FeatureWorkshop;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var api = app.MapGroup("/api/v1")
    .WithOpenApi()
    .WithDescription("Small .NET 10 logging demo APIs.");

var logs = api.MapGroup("/logs").WithTags("Logs");

// 1) Write a log entry
//    POST /api/v1/logs
//    { "level": "info", "message": "something happened" }
logs.MapPost("/", ([FromBody] LogRequest request) =>
    {
        var entry = InMemoryLogStore.Add(request.Level, request.Message);
        return Results.Created($"/api/v1/logs/{entry.Id}", entry);
    })
    .WithSummary("Write a new log entry");

// 2) Get latest N log entries
//    GET /api/v1/logs/latest?count=5
logs.MapGet("/latest", ([FromQuery] int count) =>
    {
        var latest = InMemoryLogStore.GetLatest(count <= 0 ? 10 : count);
        return Results.Ok(latest);
    })
    .WithSummary("Get latest N log entries");

// 3) Get a summary of counts by level
//    GET /api/v1/logs/summary
logs.MapGet("/summary", () =>
    {
        var (info, warning, error) = InMemoryLogStore.Summarize();
        return Results.Ok(new { info, warning, error });
    })
    .WithSummary("Get counts of log entries by level");

// 4) Terminal styling example using the new \e escape sequence
//    GET /api/v1/logs/terminal-message
logs.MapGet("/terminal-message", () =>
    {
        var payload = TerminalStyling.GetAnsiDemoMessage();
        return Results.Ok(new { payload });
    })
    .WithSummary("Shows use of the new \\e escape sequence for ANSI output");

app.Run();

