
using System.ComponentModel.DataAnnotations;
using TodoPro.Api.Models;

namespace TodoPro.Api.DTOs;

public class UpdateTodoRequest
{
    [Required(ErrorMessage = "Todo title is required.")]
    [StringLength(120, MinimumLength = 1,
        ErrorMessage = "Todo title must not exceed 120 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000,
        ErrorMessage = "Description must not exceed 1000 characters.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(TodoPriority),
        ErrorMessage = "Invalid priority. Allowed values: Low, Medium, High.")]
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    [EnumDataType(typeof(TodoStatus),
        ErrorMessage = "Invalid status. Allowed values: Pending, InProgress, Completed.")]
    public TodoStatus Status { get; set; } = TodoStatus.Pending;

    public DateTime? DueDate { get; set; }
}
