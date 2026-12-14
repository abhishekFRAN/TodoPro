using TodoPro.Api.Models;
namespace TodoPro.Api.DTOs;

public class UpdateTodoRequest
{
    public string Title {get;set;} = string.Empty;
    public string? Description {get;set;}
    public TodoPriority Priority {get;set;}
    public TodoStatus Status {get;set;}
    public DateTime? DueDate {get;set;}
}