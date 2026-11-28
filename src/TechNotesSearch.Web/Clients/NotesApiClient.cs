using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using TechNotesSearch.Contracts;

namespace TechNotesSearch.Web.Clients;

public class NotesApiClient(HttpClient http)
{
    private const string Base = "api/notes";

    public async Task<PagedResponse<NoteResponse>> GetAllAsync(
        GetNotesQuery query,
        CancellationToken ct = default
    )
    {
        var parameters = new Dictionary<string, string?>
        {
            ["search"] = query.Search,
            ["tag"] = query.Tag,
            ["isPinned"] = query.IsPinned?.ToString().ToLowerInvariant(),
            ["includeArchived"] = query.IncludeArchived?.ToString().ToLowerInvariant(),
            ["sortBy"] = query.SortBy,
            ["sortDirection"] = query.SortDirection,
            ["page"] = query.Page?.ToString(),
            ["pageSize"] = query.PageSize?.ToString(),
        };

        var url = QueryHelpers.AddQueryString(
            Base,
            parameters.Where(p => !string.IsNullOrWhiteSpace(p.Value))
        );

        var result = await http.GetFromJsonAsync<PagedResponse<NoteResponse>>(url, ct);
        return result ?? new PagedResponse<NoteResponse>();
    }

    public async Task<NoteResponse?> GetAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.GetAsync($"{Base}/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NoteResponse>(ct);
    }

    public async Task<NoteResponse?> CreateAsync(
        CreateNoteRequest request,
        CancellationToken ct = default
    )
    {
        var response = await http.PostAsJsonAsync(Base, request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NoteResponse>(ct);
    }

    public async Task<NoteResponse?> UpdateAsync(
        Guid id,
        UpdateNoteRequest request,
        CancellationToken ct = default
    )
    {
        var response = await http.PutAsJsonAsync($"{Base}/{id}", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NoteResponse>(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"{Base}/{id}", ct);
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            response.EnsureSuccessStatusCode();
        }
    }

    public Task PinAsync(Guid id, CancellationToken ct = default) =>
        this.PostActionAsync(id, "pin", ct);

    public Task UnpinAsync(Guid id, CancellationToken ct = default) =>
        this.PostActionAsync(id, "unpin", ct);

    public Task ArchiveAsync(Guid id, CancellationToken ct = default) =>
        this.PostActionAsync(id, "archive", ct);

    public Task UnarchiveAsync(Guid id, CancellationToken ct = default) =>
        this.PostActionAsync(id, "unarchive", ct);

    private async Task PostActionAsync(Guid id, string action, CancellationToken ct)
    {
        var response = await http.PostAsync($"{Base}/{id}/{action}", null, ct);
        response.EnsureSuccessStatusCode();
    }
}
