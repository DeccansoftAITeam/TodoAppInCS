using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Controllers;

/// <summary>CRUD endpoints for todos, mirroring the Python FastAPI backend.</summary>
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    // Supported priority values for filtering and updates.
    private static readonly string[] ValidPriorities = { "low", "medium", "high" };

    private readonly TodoContext _db;
    private readonly ILogger<TodosController> _logger;

    public TodosController(TodoContext db, ILogger<TodosController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET /api/todos?completed=true&priority=high&skip=0&limit=100
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoOutDto>>> GetTodos(
        [FromQuery] bool? completed,
        [FromQuery] string? priority,
        [FromQuery] string? category,
        [FromQuery] int skip = 0,
        [FromQuery] int limit = 100)
    {
        IQueryable<Todo> query = _db.Todos;

        if (completed.HasValue)
        {
            query = query.Where(t => t.Completed == completed.Value);
        }

        if (!string.IsNullOrEmpty(priority))
        {
            query = query.Where(t => t.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = NormalizeCategory(category);
            query = query.Where(t => (t.Category ?? "General") == normalizedCategory);
        }

        var todos = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(limit)
            .AsNoTracking()
            .ToListAsync();

        return Ok(todos.Select(ToOut));
    }

    // GET /api/todos/stats
    [HttpGet("stats")]
    public async Task<ActionResult<TodoStatsDto>> GetStats()
    {
        var todos = await _db.Todos.AsNoTracking().ToListAsync();

        return Ok(new TodoStatsDto
        {
            Total = todos.Count,
            Completed = todos.Count(t => t.Completed),
            Pending = todos.Count(t => !t.Completed),
            Low = todos.Count(t => t.Priority == "low"),
            Medium = todos.Count(t => t.Priority == "medium"),
            High = todos.Count(t => t.Priority == "high"),
        });
    }

    // GET /api/todos/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoOutDto>> GetTodo(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null)
        {
            return NotFound(new { detail = "Todo not found" });
        }
        return Ok(ToOut(todo));
    }

    // POST /api/todos
    [HttpPost]
    public async Task<ActionResult<TodoOutDto>> CreateTodo([FromBody] TodoCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var now = DateTime.UtcNow;
        var todo = new Todo
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            Completed = dto.Completed,
            Priority = dto.Priority,
            Category = NormalizeCategory(dto.Category),
            CreatedAt = now,
            UpdatedAt = now,
        };

        _db.Todos.Add(todo);
        await _db.SaveChangesAsync();

        var outDto = ToOut(todo);
        return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, outDto);
    }

    // PUT /api/todos/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TodoOutDto>> UpdateTodo(int id, [FromBody] TodoUpdateDto dto)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null)
        {
            return NotFound(new { detail = "Todo not found" });
        }

        if (dto.Title is { } title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest(new { detail = "Title must not be empty." });
            }
            todo.Title = title;
        }

        if (dto.Description is { } description)
        {
            todo.Description = description;
        }

        if (dto.Completed.HasValue)
        {
            todo.Completed = dto.Completed.Value;
        }

        if (dto.Priority is { } priority)
        {
            if (!ValidPriorities.Contains(priority))
            {
                return BadRequest(new { detail = "Priority must be low, medium, or high." });
            }
            todo.Priority = priority;
        }

        if (dto.Category is not null)
        {
            todo.Category = NormalizeCategory(dto.Category);
        }

        todo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToOut(todo));
    }

    // DELETE /api/todos/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        var todo = await _db.Todos.FindAsync(id);
        if (todo is null)
        {
            return NotFound(new { detail = "Todo not found" });
        }

        _db.Todos.Remove(todo);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Maps persistence model to API response DTO.
    private static TodoOutDto ToOut(Todo todo) => new()
    {
        Id = todo.Id,
        Title = todo.Title,
        Description = todo.Description,
        Completed = todo.Completed,
        Priority = todo.Priority,
        Category = NormalizeCategory(todo.Category),
        CreatedAt = todo.CreatedAt,
        UpdatedAt = todo.UpdatedAt,
    };

    // Empty or whitespace values are treated as the default category.
    private static string NormalizeCategory(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return "General";
        }

        return category.Trim();
    }
}