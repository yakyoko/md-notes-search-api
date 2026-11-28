using Microsoft.EntityFrameworkCore;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.Data.Infrastructure;

public static class SeedDb
{
    public static async Task SeedAsync(NotesDbContext dbContext)
    {
        if (await dbContext.Notes.AnyAsync())
        {
            return;
        }

        var notes = GetNotes();
        await dbContext.Notes.AddRangeAsync(notes);
        await dbContext.SaveChangesAsync();
    }

    public static List<Note> GetNotes() =>
        [
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0001-4000-8000-000000000001"),
                Title = "Welcome to Your Notes",
                Content =
                    "This is your first note. Use notes to capture ideas, to-do lists, meeting minutes, and anything else worth remembering. You can tag notes, pin the important ones to the top, and archive the ones you no longer need.",
                Tags = ["welcome", "getting-started"],
                EstimatedReadMinutes = 1,
                IsPinned = true,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 5, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 5, 9, 0, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0002-4000-8000-000000000002"),
                Title = "Weekly Grocery List",
                Content =
                    "- Eggs (12)\n- Whole milk\n- Spinach\n- Chicken thighs\n- Brown rice\n- Greek yogurt\n- Olive oil\n- Bananas\n- Coffee beans\n\nRemember to check the pantry for canned tomatoes before buying more.",
                Tags = ["shopping", "personal"],
                EstimatedReadMinutes = 1,
                IsPinned = false,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 12, 17, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 14, 8, 15, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0003-4000-8000-000000000003"),
                Title = "Sprint Planning Meeting - Q1",
                Content =
                    "Attendees: Alex, Priya, Jordan, Sam.\n\nGoals for the sprint:\n1. Finish the authentication refactor.\n2. Migrate the reporting service to .NET 9.\n3. Reduce average API response time by 20%.\n\nRisks: The reporting migration depends on the database team finishing the schema changes by Wednesday. Priya will follow up.\n\nAction items:\n- Alex: write the technical design for token refresh.\n- Jordan: set up performance benchmarks.\n- Sam: update the deployment pipeline.",
                Tags = ["work", "meeting", "planning"],
                EstimatedReadMinutes = 2,
                IsPinned = true,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 21, 10, 45, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0004-4000-8000-000000000004"),
                Title = "Book Notes: Atomic Habits",
                Content =
                    "Key takeaways:\n\n- Habits are the compound interest of self-improvement.\n- Focus on systems rather than goals.\n- Make good habits obvious, attractive, easy, and satisfying.\n- Identity-based habits stick: decide who you want to become, then prove it with small wins.\n- The two-minute rule: scale any habit down to something that takes two minutes or less.\n\nThoughts: Habit stacking (attaching a new habit to an existing one) is something I want to try with my morning routine.",
                Tags = ["books", "self-improvement", "habits"],
                EstimatedReadMinutes = 2,
                IsPinned = false,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 2, 20, 10, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 2, 20, 40, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0005-4000-8000-000000000005"),
                Title = "Trip Itinerary: Lisbon",
                Content =
                    "Day 1: Arrive, check in to the hotel in Alfama, walk to Miradouro da Senhora do Monte for sunset.\nDay 2: Belem Tower, Jeronimos Monastery, pasteis de nata at Pasteis de Belem.\nDay 3: Day trip to Sintra - Pena Palace and Quinta da Regaleira.\nDay 4: Tram 28, LX Factory, dinner with live fado.\nDay 5: Souvenir shopping, depart in the evening.\n\nBook in advance: Pena Palace tickets, fado dinner reservation.",
                Tags = ["travel", "planning", "personal"],
                EstimatedReadMinutes = 2,
                IsPinned = false,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 10, 11, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 18, 19, 25, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0006-4000-8000-000000000006"),
                Title = "EF Core Cheat Sheet",
                Content =
                    "Common commands:\n\ndotnet ef migrations add <Name>\ndotnet ef database update\ndotnet ef migrations remove\ndotnet ef migrations script\n\nTips:\n- Use AsNoTracking() for read-only queries.\n- Prefer Include/ThenInclude over lazy loading to avoid N+1 queries.\n- Use HasData() for seed data and always provide fixed keys.\n- Configure value converters for custom types and primitive collections where needed.",
                Tags = ["dev", "dotnet", "efcore", "reference"],
                EstimatedReadMinutes = 2,
                IsPinned = true,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 11, 1, 8, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 6, 16, 0, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0007-4000-8000-000000000007"),
                Title = "Old Project Ideas",
                Content =
                    "Ideas from last year that I never got to:\n\n- A recipe manager with ingredient-based search.\n- A habit tracker with streak visualizations.\n- A CLI tool to batch-rename photos using EXIF dates.\n\nArchiving this for now, but worth revisiting if I have a free weekend.",
                Tags = ["ideas", "projects"],
                EstimatedReadMinutes = 1,
                IsPinned = false,
                IsArchived = true,
                CreatedAt = new DateTime(2025, 6, 15, 13, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 3, 9, 30, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0008-4000-8000-000000000008"),
                Title = "Workout Plan",
                Content =
                    "Monday: Upper body (bench press, rows, overhead press, curls).\nWednesday: Lower body (squats, Romanian deadlifts, lunges, calf raises).\nFriday: Full body plus 15 minutes of core.\nSaturday: Long walk or easy run, 30-45 minutes.\n\nProgression: add 2.5 kg to compound lifts every two weeks if all reps are completed with good form. Sleep at least 7 hours and keep protein around 1.6 g per kg of body weight.",
                Tags = ["health", "fitness", "personal"],
                EstimatedReadMinutes = 2,
                IsPinned = false,
                IsArchived = false,
                CreatedAt = new DateTime(2026, 3, 10, 6, 45, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 3, 24, 6, 50, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0009-4000-8000-000000000009"),
                Title = "Retrospective: Release 2.4",
                Content =
                    "What went well:\n- Zero-downtime deployment worked as planned.\n- Cross-team communication was much improved.\n\nWhat could be better:\n- Test environment was unstable for two days.\n- Release notes were written too late.\n\nActions:\n- Add smoke tests to the staging pipeline.\n- Start drafting release notes at the beginning of the sprint.",
                Tags = ["work", "retrospective"],
                EstimatedReadMinutes = 1,
                IsPinned = false,
                IsArchived = true,
                CreatedAt = new DateTime(2025, 11, 22, 15, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 11, 25, 9, 0, 0, DateTimeKind.Utc),
            },
            new Note
            {
                Id = Guid.Parse("a1b2c3d4-0010-4000-8000-000000000010"),
                Title = "Gift Ideas",
                Content =
                    "Mom: a nice set of gardening tools or a subscription to a plant box.\nDad: a quality thermos and a paperback mystery bundle.\nSam: board game night starter kit.\nPriya: handmade ceramic mug set from the local market.\n\nBudget: roughly 40 to 60 per person. Order by the 10th to avoid shipping delays.",
                Tags = ["personal", "gifts"],
                EstimatedReadMinutes = 1,
                IsPinned = false,
                IsArchived = false,
                CreatedAt = new DateTime(2025, 3, 28, 18, 20, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 3, 28, 18, 20, 0, DateTimeKind.Utc),
            },
        ];
}
