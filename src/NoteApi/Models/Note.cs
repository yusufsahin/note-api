namespace NoteApi.Models;

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public record NoteCreateDto(string Title, string? Content);
public record NoteUpdateDto(string Title, string? Content);

