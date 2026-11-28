using Microsoft.EntityFrameworkCore;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.Data.Infrastructure;

public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes { get; set; }
}
