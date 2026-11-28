using TechNotesSearch.API.Services;
using TechNotesSearch.Contracts;
using TechNotesSearch.Data.Models;

namespace TechNotesSearch.API.Controllers;

public static class NotesEndpoints
{
    public static void MapNotesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/notes").WithTags("Notes");

        group.MapPost("", CreateNote).WithName("CreateNote");
        group.MapGet("", GetAllNotes).WithName("GetAllNotes");
        group.MapGet("{id:guid}", GetNote).WithName("GetNoteById");
        group.MapPut("{id:guid}", UpdateNote).WithName("UpdateNote");
        group.MapDelete("{id:guid}", DeleteNote).WithName("DeleteNote");

        group.MapPost("{id:guid}/pin", PinNote).WithName("PinNote");
        group.MapPost("{id:guid}/unpin", UnpinNote).WithName("UnpinNote");

        group.MapPost("{id:guid}/archive", ArchiveNote).WithName("ArchiveNote");
        group.MapPost("{id:guid}/unarchive", UnarchiveNote).WithName("UnarchiveNote");
    }

    private static async Task<IResult> CreateNote(
        CreateNoteRequest request,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.CreateAsync(request, ct);
        return Results.Created(nameof(GetNote), note);
    }

    private static async Task<IResult> GetAllNotes(
        [AsParameters] GetNotesQuery query,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var result = await noteService.GetAllAsync(query, ct);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.GetByIdAsync(id, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }

    private static async Task<IResult> UpdateNote(
        Guid id,
        UpdateNoteRequest request,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.UpdateAsync(id, request, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }

    private static async Task<IResult> DeleteNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var deleted = await noteService.DeleteAsync(id, ct);
        return deleted ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> PinNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.PinAsync(id, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }

    private static async Task<IResult> UnpinNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.UnpinAsync(id, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }

    private static async Task<IResult> ArchiveNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.ArchiveAsync(id, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }

    private static async Task<IResult> UnarchiveNote(
        Guid id,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.UnarchiveAsync(id, ct);
        return note is null ? Results.NotFound() : Results.Ok(note);
    }
}
