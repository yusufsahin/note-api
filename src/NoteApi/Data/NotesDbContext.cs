using Microsoft.EntityFrameworkCore;
using NoteApi.Models;

namespace NoteApi.Data;

public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var note = modelBuilder.Entity<Note>();
        note.ToTable("Notes");
        note.HasKey(n => n.Id);
        note.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(200);
        note.Property(n => n.Content)
            .HasMaxLength(4000);
        note.Property(n => n.CreatedAtUtc)
            .IsRequired();
        note.Property(n => n.UpdatedAtUtc)
            .IsRequired();
    }
}

