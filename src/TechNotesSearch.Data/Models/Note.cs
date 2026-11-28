using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechNotesSearch.Data.Models;

public class Note
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(300)]
    public required string Title { get; set; }

    [Required]
    [MaxLength(20000)]
    public required string Content { get; set; }

    public List<string> Tags { get; set; } = [];

    public int EstimatedReadMinutes { get; set; }
    public bool IsPinned { get; set; }
    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
