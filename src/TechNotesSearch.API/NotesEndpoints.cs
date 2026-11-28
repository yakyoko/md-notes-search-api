using TechNotesSearch.API.Contracts;
using TechNotesSearch.API.Services;

namespace TechNotesSearch.API;

public static class NotesEndpoints
{
    public static void MapNotesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/notes").WithTags("Notes");

        group.MapPost("", CreateNote);
        group.MapGet("", GetAllNotes);
        group.MapGet("{id:guid}", GetNote);
        group.MapPut("{id:guid}", UpdateNote);
        group.MapDelete("{id:guid}", DeleteNote);
    }

    private static async Task<IResult> CreateNote(
        CreateNoteRequest request,
        INoteService noteService,
        CancellationToken ct
    )
    {
        var note = await noteService.CreateAsync(request, ct);
        return Results.Created($"/api/notes/{note.Id}", note);
    }

    private static async Task<IResult> GetAllNotes(INoteService noteService, CancellationToken ct)
    {
        var notes = await noteService.GetAllAsync(ct);
        return Results.Ok(notes);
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
}
