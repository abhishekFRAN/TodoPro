using TodoPro.Api.Models;
namespace TodoPro.Api.DTOs;
public class CreateTodoRequest
{
    public string Title {get;set;} = string.Empty;
    public string? Description {get;set;}
    public TodoPriority Priority {get;set;} = TodoPriority.Medium;
    public DateTime? DueDate {get;set;}
}