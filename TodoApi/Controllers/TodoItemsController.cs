using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TodoItemsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.TodoItems
            .Include(ti => ti.TodoList)
            .Include(ti => ti.Category)
            .ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.TodoItems
            .Include(ti => ti.TodoList)
            .Include(ti => ti.Category)
            .FirstOrDefaultAsync(ti => ti.Id == id);
        return item is null ? NotFound() : Ok(item);
    }
}