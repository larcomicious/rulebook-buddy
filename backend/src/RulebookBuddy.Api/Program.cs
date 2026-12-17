using System.ComponentModel.DataAnnotations;

using Microsoft.EntityFrameworkCore;
using RulebookBuddy.Api.Data;
using RulebookBuddy.Api.Models;
using RulebookBuddy.Api.Models.Requests;


var builder = WebApplication.CreateBuilder(args);

// Register database
builder.Services.AddDbContext<RulebookBuddyDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Create a game
app.MapPost("/api/games", async (CreateGameRequest request, RulebookBuddyDbContext db) =>
{
    // Validate request
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    if (!Validator.TryValidateObject(
        request,
        validationContext,
        validationResults,
        validateAllProperties: true))
    {
        return Results.ValidationProblem(
            validationResults
                .GroupBy(r => r.MemberNames.FirstOrDefault() ?? "Request")
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.ErrorMessage ?? "Invalid value").ToArray()
                )
        );
    }

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["Name"] = ["Game name cannot be empty."]
            }
        );
    }

    var name = request.Name.Trim();

    // Check for duplicate names
    var alreadyExists = await db.Games
        .AnyAsync(g => g.Name == name);

    if (alreadyExists)
    {
        return Results.Conflict(
            new { message = "A game with this name already exists." }
        );
    }

    // Create entity
    var game = new Game
    {
        Id = Guid.NewGuid(),
        Name = name,
        Description = request.Description?.Trim()
    };

    // Save to database
    db.Games.Add(game);
    await db.SaveChangesAsync();

    return Results.CreatedAtRoute(
        "GetGameById",
        new { id = game.Id },
        game
    );
})
.WithName("CreateGame");

// Get all games (read only for now)
app.MapGet("/api/games", async (RulebookBuddyDbContext db) =>
{
    var games = await db.Games
        .AsNoTracking()
        .OrderBy(g => g.Name)
        .ToListAsync();

    return Results.Ok(games);
})
.WithName("GetGames");

// Get a game by ID
app.MapGet("/api/games/{id:guid}", async (Guid id, RulebookBuddyDbContext db) =>
{
    var game = await db.Games
        .AsNoTracking()
        .FirstOrDefaultAsync(g => g.Id == id);

    if (game is null)
    {
        return Results.NotFound(
            new { message = "Game not found." }
        );
    }

    return Results.Ok(game);
})
.WithName("GetGameById");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// testing connection
app.MapGet("/db-check", async (RulebookBuddyDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();

    return canConnect
        ? Results.Ok("Successfully connected to PostgreSQL!")
        : Results.Problem("Could not connect to PostgreSQL.");
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
