using Microsoft.AspNetCore.Mvc;
using TodoPro.Api.DTOs;
using TodoPro.Api.Services;

namespace TodoPro.Api.Controllers;

[ApiController] // field validation agar nahi hai then status code bhejna iiska kam hai 
[Route("api/[controller]")]  // 
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoRequest request)
    {
        var todo = await _todoService.CreateAsync(request);
        return CreatedAtAction(
            nameof(GetById),
            new { id = todo.Id },
            todo

        );
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = _todoService.GetAllAsync();
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var todo = await _todoService.GetByIdAsync(id);
        if (todo is null)
            return NotFound();
        return Ok(todo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateTodoRequest request)
    {
        var updated = await _todoService.UpdateAsync(id, request);
        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var updated = await _todoService.SoftDeleteAsync(id);
        if (!updated)
            return NotFound();
        return NoContent();
    }

    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore(string id)
    {
        var restore = await _todoService.RestoreAsync(id);
        if (!restore)
            return NotFound();
        return NoContent();
    }
}