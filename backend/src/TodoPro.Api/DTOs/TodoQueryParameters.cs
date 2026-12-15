
using System.ComponentModel.DataAnnotations;
using TodoPro.Api.Models;

namespace TodoPro.Api.DTOs;

public class TodoQueryParameters
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Page must be greater than zero.")]
    public int Page { get; set; } = 1;

    [Range(1, 100,
        ErrorMessage = "Page size must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;

    [StringLength(100,
        ErrorMessage = "Search text cannot exceed 100 characters.")]
    public string? Search { get; set; }

    [EnumDataType(typeof(TodoStatus),
        ErrorMessage = "Invalid Todo status.")]
    public TodoStatus? Status { get; set; }

    [EnumDataType(typeof(TodoPriority),
        ErrorMessage = "Invalid Todo priority.")]
    public TodoPriority? Priority { get; set; }

    [RegularExpression(
        "^(title|createdAt|updatedAt|dueDate|priority)$",
        ErrorMessage = "Invalid sort field.")]
    public string SortBy { get; set; } = "createdAt";

    [RegularExpression(
        "^(asc|desc)$",
        ErrorMessage = "Sort direction must be asc or desc.")]
    public string SortDirection { get; set; } = "desc";
}
