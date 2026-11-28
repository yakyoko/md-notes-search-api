using System.ComponentModel.DataAnnotations;

namespace TechNotesSearch.API.Contracts;

public class UpdateNoteRequest
{
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(20000)]
    public string Content { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();
}
