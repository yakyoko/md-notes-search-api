using TechNotesSearch.API.Contracts;
using TechNotesSearch.API.Helpers;
using TechNotesSearch.API.Mapping;
using TechNotesSearch.Data.Models;
using TechNotesSearch.Data.Repositories;

namespace TechNotesSearch.API.Services;

public class NoteService(INoteRepository noteRepository) : INoteService
{
    public async Task<NoteResponse> CreateAsync(
        CreateNoteRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var now = DateTime.UtcNow;

        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Content = request.Content,
            Tags = MarkdownHelper.MergeTags(request.Tags, request.Content),
            EstimatedReadMinutes = MarkdownHelper.CalculateReadTime(request.Content),
            IsPinned = false,
            IsArchived = false,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await noteRepository.AddAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }

    public async Task<PagedResponse<NoteResponse>> GetAllAsync(
        GetNotesQuery query,
        CancellationToken cancellationToken = default
    )
    {
        query.Page ??= 1;
        query.PageSize ??= 20;
        query.SortBy ??= "updatedAt";
        query.SortDirection ??= "desc";
        query.IncludeArchived ??= false;

        query.Page = Math.Max(1, query.Page.Value);
        query.PageSize = Math.Clamp(query.PageSize.Value, 1, 100);

        var (items, totalCount) = await noteRepository.GetAllAsync(query, cancellationToken);

        return new PagedResponse<NoteResponse>
        {
            Items = [.. items.Select(n => n.MapToResponse())],
            Page = query.Page.Value,
            PageSize = query.PageSize.Value,
            TotalCount = totalCount,
        };
    }

    public async Task<NoteResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        return note is null ? null : note.MapToResponse();
    }

    public async Task<NoteResponse?> UpdateAsync(
        Guid id,
        UpdateNoteRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return null;
        }

        note.Title = request.Title.Trim();
        note.Content = request.Content;
        note.Tags = MarkdownHelper.MergeTags(request.Tags, request.Content);
        note.EstimatedReadMinutes = MarkdownHelper.CalculateReadTime(request.Content);
        note.UpdatedAt = DateTime.UtcNow;

        await noteRepository.UpdateAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await noteRepository.DeleteAsync(id, cancellationToken);

        if (deleted)
        {
            await noteRepository.SaveChangesAsync(cancellationToken);
        }

        return deleted;
    }

    public async Task<NoteResponse?> PinAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return null;
        }

        if (note.IsPinned)
        {
            return note.MapToResponse();
        }

        note.IsPinned = true;
        note.UpdatedAt = DateTime.UtcNow;

        await noteRepository.UpdateAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }

    public async Task<NoteResponse?> UnpinAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return null;
        }

        if (!note.IsPinned)
        {
            return note.MapToResponse();
        }

        note.IsPinned = false;
        note.UpdatedAt = DateTime.UtcNow;

        await noteRepository.UpdateAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }

    public async Task<NoteResponse?> ArchiveAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return null;
        }

        if (note.IsArchived)
        {
            return note.MapToResponse();
        }

        note.IsArchived = true;
        note.IsPinned = false;
        note.UpdatedAt = DateTime.UtcNow;

        await noteRepository.UpdateAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }

    public async Task<NoteResponse?> UnarchiveAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (note is null)
        {
            return null;
        }

        if (!note.IsArchived)
        {
            return note.MapToResponse();
        }

        note.IsArchived = false;
        note.UpdatedAt = DateTime.UtcNow;

        await noteRepository.UpdateAsync(note, cancellationToken);
        await noteRepository.SaveChangesAsync(cancellationToken);

        return note.MapToResponse();
    }
}
