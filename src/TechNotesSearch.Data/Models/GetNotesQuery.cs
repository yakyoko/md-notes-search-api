namespace TechNotesSearch.API.Contracts;

public class GetNotesQuery
{
    public string? Search { get; set; }
    public string? Tag { get; set; }
    public bool? IsPinned { get; set; }
    public bool IncludeArchived { get; set; } = false;

    public string SortBy { get; set; } = "updatedAt";
    public string SortDirection { get; set; } = "desc";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
