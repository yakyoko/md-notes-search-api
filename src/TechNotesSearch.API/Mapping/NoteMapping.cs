using TechNotesSearch.API.Contracts;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.API.Mapping;

public static class NoteMapping
{
    public static NoteResponse MapToResponse(this Note note) =>
        new()
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            Tags = [.. note.Tags],
            EstimatedReadMinutes = note.EstimatedReadMinutes,
            IsPinned = note.IsPinned,
            IsArchived = note.IsArchived,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt,
        };
}
