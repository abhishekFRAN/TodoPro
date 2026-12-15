using TodoPro.Api.Models;

namespace TodoPro.Api.DTOs;

public class TodoQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }

    public TodoStatus? Status { get; set; }
    public TodoPriority Priority { get; set; }

    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";

}