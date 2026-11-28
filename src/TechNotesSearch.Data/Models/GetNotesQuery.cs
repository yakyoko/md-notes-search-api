namespace TechNotesSearch.API.Contracts;

public class GetNotesQuery
{
    public string? Search { get; set; }
    public string? Tag { get; set; }
    public bool? IsPinned { get; set; }
    public bool? IncludeArchived { get; set; }

    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }

    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
