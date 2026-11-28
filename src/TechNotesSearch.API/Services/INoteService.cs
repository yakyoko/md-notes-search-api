using TechNotesSearch.Contracts;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.API.Services;

public interface INoteService
{
    Task<NoteResponse> CreateAsync(
        CreateNoteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<PagedResponse<NoteResponse>> GetAllAsync(
        GetNotesQuery query,
        CancellationToken cancellationToken = default
    );

    Task<NoteResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NoteResponse?> UpdateAsync(
        Guid id,
        UpdateNoteRequest request,
        CancellationToken cancellationToken = default
    );

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NoteResponse?> PinAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NoteResponse?> UnpinAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NoteResponse?> ArchiveAsync(Guid id, CancellationToken cancellationToken = default);

    Task<NoteResponse?> UnarchiveAsync(Guid id, CancellationToken cancellationToken = default);
}
