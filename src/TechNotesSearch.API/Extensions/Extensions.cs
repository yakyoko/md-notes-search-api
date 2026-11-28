using Microsoft.EntityFrameworkCore;
using TechNotesSearch.Data.Infrastructure;

namespace TechNotesSearch.API.Extensions;

public static class Extensions
{
    public static async Task ApplyMigrationsAsync(
        this IServiceProvider services,
        IHostEnvironment environment
    )
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
        await db.Database.MigrateAsync();
    }

    public static async Task SeedDatabase(
        this IServiceProvider services,
        IHostEnvironment environment
    )
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
        await SeedDb.SeedAsync(db);
    }
}
