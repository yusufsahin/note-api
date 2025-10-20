using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NoteApi.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<NotesDbContext>
{
    public NotesDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<NotesDbContext>();
        var cs = Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__DEFAULTCONNECTION")
                 ?? "Server=localhost,1433;Database=NotesDb;User ID=sa;Password=Your_password123;TrustServerCertificate=True;Encrypt=False";
        optionsBuilder.UseSqlServer(cs);
        return new NotesDbContext(optionsBuilder.Options);
    }
}

