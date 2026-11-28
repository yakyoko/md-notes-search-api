using Microsoft.EntityFrameworkCore;
using TechNotesSearch.API.Contracts;
using TechNotesSearch.Data.Infrastructure;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.Data.Repositories;

public class NoteRepository(NotesDbContext dbContext) : INoteRepository
{
    public async Task<Note> AddAsync(Note note, CancellationToken cancellationToken = default)
    {
        await dbContext.Notes.AddAsync(note, cancellationToken);
        return note;
    }

    public async Task<(IReadOnlyList<Note> Items, int TotalCount)> GetAllAsync(
        GetNotesQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var q = dbContext.Notes.AsNoTracking();

        q = ApplyFilters(q, query);

        var totalCount = await q.CountAsync(cancellationToken);

        q = ApplySorting(q, query);

        var items = await ApplyPagination(q, query).ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Notes.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    }

    public Task UpdateAsync(Note note, CancellationToken cancellationToken = default)
    {
        dbContext.Notes.Update(note);
        return Task.CompletedTask;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var note = await dbContext.Notes.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

        if (note is null)
        {
            return false;
        }

        dbContext.Notes.Remove(note);
        return true;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Note> ApplyFilters(IQueryable<Note> query, GetNotesQuery filter)
    {
        if (filter.IncludeArchived is not true)
        {
            query = query.Where(n => !n.IsArchived);
        }

        query = filter.IsPinned switch
        {
            true => query.Where(n => n.IsPinned),
            false => query.Where(n => !n.IsPinned),
            null => query,
        };

        if (filter.Search is { Length: > 0 })
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(n =>
                n.Title.ToLower().Contains(search) || n.Content.ToLower().Contains(search)
            );
        }

        if (filter.Tag is { Length: > 0 })
        {
            var tag = filter.Tag.Trim().ToLower();
            query = query.Where(n => n.Tags.Contains(tag));
        }

        return query;
    }

    private static IQueryable<Note> ApplySorting(IQueryable<Note> query, GetNotesQuery filter)
    {
        var sortBy = filter.SortBy?.ToLowerInvariant() ?? "updatedat";
        var direction = filter.SortDirection?.ToLowerInvariant() ?? "desc";

        return (sortBy, direction) switch
        {
            ("title", "asc") => query.OrderBy(n => n.Title),
            ("title", _) => query.OrderByDescending(n => n.Title),

            ("createdat", "asc") => query.OrderBy(n => n.CreatedAt),
            ("createdat", _) => query.OrderByDescending(n => n.CreatedAt),

            ("readtime", "asc") => query.OrderBy(n => n.EstimatedReadMinutes),
            ("readtime", _) => query.OrderByDescending(n => n.EstimatedReadMinutes),

            (_, "asc") => query.OrderBy(n => n.IsPinned).ThenBy(n => n.UpdatedAt),
            _ => query.OrderByDescending(n => n.IsPinned).ThenByDescending(n => n.UpdatedAt),
        };
    }

    private static IQueryable<Note> ApplyPagination(IQueryable<Note> query, GetNotesQuery filter)
    {
        var page = Math.Max(1, filter.Page ?? 1);
        var pageSize = Math.Clamp(filter.PageSize ?? 20, 1, 100);

        return query.Skip((page - 1) * pageSize).Take(pageSize);
    }
}
