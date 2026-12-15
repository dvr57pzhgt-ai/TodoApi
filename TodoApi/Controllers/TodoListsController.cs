using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoListsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TodoListsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.TodoLists
            .Include(tl => tl.User)
            .Include(tl => tl.Items)
            .ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var list = await _db.TodoLists
            .Include(tl => tl.User)
            .Include(tl => tl.Items)
            .FirstOrDefaultAsync(tl => tl.Id == id);
        return list is null ? NotFound() : Ok(list);
    }
}