namespace TechNotesSearch.Contracts;

public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(this.TotalCount / (double)this.PageSize);

    public bool HasPreviousPage => this.Page > 1;

    public bool HasNextPage => this.Page < this.TotalPages;
}
