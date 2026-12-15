namespace TodoPro.Api.DTOs;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public long TotalRecords { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }

}