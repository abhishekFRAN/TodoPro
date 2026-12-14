using Microsoft.AspNetCore.Mvc;
using TodoPro.Api.Services;

namespace TodoPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;

    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpPost]

    [HttpGet]

    [HttpGet("{id}")]

    [HttpPut("{id}")]

    [HttpDelete("{id}")]

    [HttpPatch("{id}/restore")]
}