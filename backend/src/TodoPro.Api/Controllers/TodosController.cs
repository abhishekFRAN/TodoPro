using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using TodoPro.Api.Common.Responses;
using TodoPro.Api.DTOs;
using TodoPro.Api.Models;
using TodoPro.Api.Services;
using MongoDB.Bson;
using Microsoft.AspNetCore.Authorization;
namespace TodoPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[AutoValidateAntiforgeryToken]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpPost]
    public async Task<ApiResponse<Todo>> Create(CreateTodoRequest request)
    {
        ApiResponse<Todo> response = new();

        try
        {
            response.Result = await _todoService.CreateAsync(request);
            response.Status = true;
            response.Message = "Todo created successfully.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }

        return response;
    }

    [HttpGet]
    // public async Task<ApiResponse<List<Todo>>> GetAll()
    // {
    //     ApiResponse<List<Todo>> response = new();

    //     try
    //     {
    //         response.Result = await _todoService.GetAllAsync();
    //         response.Status = true;
    //         response.Message = "Todos fetched successfully.";
    //     }
    //     catch (Exception ex)
    //     {
    //         response.AddError(ex);
    //     }

    //     return response;
    // }

    [HttpGet]
    public async Task<ApiResponse<PagedResult<Todo>>> GetAll(
        [FromQuery] TodoQueryParameters parameters)
    {
        ApiResponse<PagedResult<Todo>> response = new();
        try
        {
            response.Result = await _todoService.GetAllAsync(parameters);
            response.Status = true;
            response.Message = "Todo fetched successfully";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }
        return response;
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<Todo>> GetById(string id)
    {
        ApiResponse<Todo> response = new();

        try
        {
            var todo = await _todoService.GetByIdAsync(id);

            if (todo is null)
            {
                response.AddError("TODO_NOT_FOUND", "Todo not found.");
                return response;
            }

            response.Result = todo;
            response.Status = true;
            response.Message = "Todo fetched successfully.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }

        return response;
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse<bool>> Update(
        string id,
        UpdateTodoRequest request)
    {
        ApiResponse<bool> response = new();

        try
        {
            var updated = await _todoService.UpdateAsync(id, request);

            if (!updated)
            {
                response.AddError("TODO_NOT_FOUND", "Todo not found.");
                return response;
            }

            response.Result = true;
            response.Status = true;
            response.Message = "Todo updated successfully.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }

        return response;
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse<bool>> Delete(string id)
    {
        ApiResponse<bool> response = new();

        try
        {
            var deleted = await _todoService.SoftDeleteAsync(id);

            if (!deleted)
            {
                response.AddError("TODO_NOT_FOUND", "Todo not found.");
                return response;
            }

            response.Result = true;
            response.Status = true;
            response.Message = "Todo moved to trash successfully.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }

        return response;
    }

    [HttpPatch("{id}/restore")]
    public async Task<ApiResponse<bool>> Restore(string id)
    {
        ApiResponse<bool> response = new();

        try
        {
            var restored = await _todoService.RestoreAsync(id);

            if (!restored)
            {
                response.AddError("TODO_NOT_FOUND", "Deleted Todo not found.");
                return response;
            }

            response.Result = true;
            response.Status = true;
            response.Message = "Todo restored successfully.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }

        return response;
    }

    [HttpGet("trash")]
    public async Task<ApiResponse<PagedResult<Todo>>> GetTrash(
        [FromQuery] TodoQueryParameters parameters)

    {
        ApiResponse<PagedResult<Todo>> response = new();
        try
        {
            response.Result = await _todoService.GetTrashAsync(parameters);
            response.Status = true;
            response.Message = "Trash Fetched Successfully";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }
        return response;
    }

    [HttpDelete("{id}/permanent")]
    public async Task<ApiResponse<bool>> PermanentDelete(string id)
    {
        ApiResponse<bool> response = new();
        try
        {
            var delete = await _todoService.PermanentDeleteAsync(id);
            if (!delete)
            {
                response.AddError(
                    "ToDo Not Found",
                    "Deleted todo not found in the Trash."
                );
                return response;
            }
            response.Result = true;
            response.Status = true;
            response.Message = "Todo Permanently Deleted.";
        }
        catch (Exception ex)
        {
            response.AddError(ex);
        }
        return response;
    }


    private static bool IsValidObjectId(string id)
    {
        return ObjectId.TryParse(id, out _);
    }


}
