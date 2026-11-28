using TechNotesSearch.API.Contracts;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.Data.Repositories;

public interface INoteRepository
{
    Task<Note> AddAsync(Note note, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Note> Items, int TotalCount)> GetAllAsync(
        GetNotesQuery query,
        CancellationToken cancellationToken = default
    );

    Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task UpdateAsync(Note note, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
