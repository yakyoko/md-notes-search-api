using System.ComponentModel.DataAnnotations;

namespace TechNotesSearch.API.Contracts;

public class CreateNoteRequest
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(300, ErrorMessage = "Title cannot be longer than 300 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    [MaxLength(20000, ErrorMessage = "Content cannot be longer than 20 000 characters")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Optional. Tags can also be extracted from the Markdown content (#tag).
    /// </summary>
    public List<string> Tags { get; set; } = new();
}
