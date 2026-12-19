using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Mappings;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoListService : ITodoListService
{
    private readonly AppDbContext _db;
    private readonly IUnitOfWork _uow;

    public TodoListService(AppDbContext db, IUnitOfWork uow)
    {
        _db = db;
        _uow = uow;
    }

    public async Task<IEnumerable<TodoListDto>> GetAllAsync()
    {
        var lists = await _db.TodoLists.AsNoTracking().ToListAsync();
        var items = await _db.TodoItems.AsNoTracking().ToListAsync();

        return lists.Select(tl => new TodoListDto
        {
            Id = tl.Id,
            Title = tl.Title,
            CreatedAt = tl.CreatedAt,
            UserId = tl.UserId,
            Items = items.Where(i => i.TodoListId == tl.Id).Select(i => new TodoItemDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                IsCompleted = i.IsCompleted,
                DueDate = i.DueDate,
                TodoListId = i.TodoListId,
                CategoryId = i.CategoryId
            }).ToList()
        }).ToList();
    }

    public async Task<TodoListDto> GetByIdAsync(int id)
    {
        var tl = await _db.TodoLists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (tl is null)
            throw new NotFoundException($"Список с ID {id} не найден.");

        var items = await _db.TodoItems.AsNoTracking()
            .Where(i => i.TodoListId == id)
            .ToListAsync();

        return new TodoListDto
        {
            Id = tl.Id,
            Title = tl.Title,
            CreatedAt = tl.CreatedAt,
            UserId = tl.UserId,
            Items = items.Select(i => new TodoItemDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                IsCompleted = i.IsCompleted,
                DueDate = i.DueDate,
                TodoListId = i.TodoListId,
                CategoryId = i.CategoryId
            }).ToList()
        };
    }

    public async Task<TodoListDto> CreateAsync(TodoListCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Поле 'Title' обязательно для заполнения.");

        int userId = dto.UserId;
        if (userId <= 0)
        {
            userId = await _db.Users.Select(u => u.Id).FirstOrDefaultAsync();
            if (userId == 0)
                throw new ValidationException("В базе нет ни одного пользователя.");
        }
        else if (!await _db.Users.AnyAsync(u => u.Id == userId))
        {
            throw new ValidationException($"Пользователь с ID {userId} не найден.");
        }

        var entity = dto.ToEntity();
        entity.UserId = userId;

        await _uow.Repository<TodoList>().AddAsync(entity);
        await _uow.SaveChangesAsync();
        return entity.ToDto();
    }

    public async Task UpdateAsync(int id, TodoListUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Поле 'Title' обязательно для заполнения.");

        var repo = _uow.Repository<TodoList>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Список с ID {id} не найден.");

        dto.UpdateEntity(entity);
        await repo.UpdateAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repo = _uow.Repository<TodoList>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Список с ID {id} не найден.");

        await repo.DeleteAsync(entity);
        await _uow.SaveChangesAsync();
    }
}