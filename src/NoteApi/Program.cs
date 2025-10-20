using Microsoft.EntityFrameworkCore;
using NoteApi.Data;
using NoteApi.Models;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                        ?? "Server=localhost,1433;Database=NotesDb;User ID=sa;Password=Your_password123;TrustServerCertificate=True;Encrypt=False";

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        sql.EnableRetryOnFailure(maxRetryCount: 10, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
    }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Apply migrations at startup with retry while SQL Server initializes
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    const int maxAttempts = 30;
    var attempt = 0;
    while (true)
    {
        try
        {
            db.Database.Migrate();
            break;
        }
        catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
        {
            attempt++;
            if (attempt >= maxAttempts) throw;
            logger.LogWarning(ex, "Database not ready. Retrying {Attempt}/{MaxAttempts}...", attempt, maxAttempts);
            Thread.Sleep(TimeSpan.FromSeconds(2));
        }
    }
}

app.MapGet("/api/notes", async (NotesDbContext db) =>
    await db.Notes
        .OrderByDescending(n => n.UpdatedAtUtc)
        .ToListAsync());

app.MapGet("/api/notes/{id:int}", async (int id, NotesDbContext db) =>
    await db.Notes.FindAsync(id)
        is Note note
            ? Results.Ok(note)
            : Results.NotFound());

app.MapPost("/api/notes", async (NoteCreateDto dto, NotesDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title is required."] });

    var now = DateTime.UtcNow;
    var note = new Note
    {
        Title = dto.Title.Trim(),
        Content = string.IsNullOrWhiteSpace(dto.Content) ? null : dto.Content,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };
    db.Notes.Add(note);
    await db.SaveChangesAsync();
    return Results.Created($"/api/notes/{note.Id}", note);
});

app.MapPut("/api/notes/{id:int}", async (int id, NoteUpdateDto dto, NotesDbContext db) =>
{
    var note = await db.Notes.FindAsync(id);
    if (note is null) return Results.NotFound();

    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title is required."] });

    note.Title = dto.Title.Trim();
    note.Content = string.IsNullOrWhiteSpace(dto.Content) ? null : dto.Content;
    note.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/notes/{id:int}", async (int id, NotesDbContext db) =>
{
    var note = await db.Notes.FindAsync(id);
    if (note is null) return Results.NotFound();
    db.Notes.Remove(note);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
