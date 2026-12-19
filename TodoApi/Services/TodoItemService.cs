using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Mappings;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoItemService : ITodoItemService
{
    private readonly AppDbContext _db;
    private readonly IUnitOfWork _uow;

    public TodoItemService(AppDbContext db, IUnitOfWork uow)
    {
        _db = db;
        _uow = uow;
    }

    public async Task<IEnumerable<TodoItemDto>> GetAllAsync()
    {
        var items = await _db.TodoItems.AsNoTracking().ToListAsync();
        var categories = await _db.Categories.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name);

        return items.Select(i => new TodoItemDto
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            IsCompleted = i.IsCompleted,
            DueDate = i.DueDate,
            TodoListId = i.TodoListId,
            CategoryId = i.CategoryId,
            CategoryName = i.CategoryId.HasValue && categories.TryGetValue(i.CategoryId.Value, out var name)
                ? name
                : null
        }).ToList();
    }

    public async Task<TodoItemDto> GetByIdAsync(int id)
    {
        var item = await _db.TodoItems.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
            throw new NotFoundException($"Задача с ID {id} не найдена.");

        string? categoryName = null;
        if (item.CategoryId.HasValue)
        {
            categoryName = await _db.Categories.AsNoTracking()
                .Where(c => c.Id == item.CategoryId.Value)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
        }

        return new TodoItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            DueDate = item.DueDate,
            TodoListId = item.TodoListId,
            CategoryId = item.CategoryId,
            CategoryName = categoryName
        };
    }

    public async Task<TodoItemDto> CreateAsync(TodoItemCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Поле 'Title' обязательно для заполнения.");

        int todoListId = dto.TodoListId.GetValueOrDefault();
        if (todoListId <= 0)
        {
            todoListId = await _db.TodoLists.Select(tl => tl.Id).FirstOrDefaultAsync();
            if (todoListId == 0)
                throw new ValidationException("В базе нет ни одного списка дел.");
        }
        else if (!await _db.TodoLists.AnyAsync(tl => tl.Id == todoListId))
        {
            throw new ValidationException($"Список с ID {todoListId} не найден.");
        }

        int? categoryId = dto.CategoryId;
        if (!categoryId.HasValue || categoryId.Value <= 0)
        {
            categoryId = await _db.Categories.Select(c => (int?)c.Id).FirstOrDefaultAsync();
        }
        else if (!await _db.Categories.AnyAsync(c => c.Id == categoryId.Value))
        {
            throw new ValidationException($"Категория с ID {categoryId} не найдена.");
        }

        var entity = dto.ToEntity();
        entity.TodoListId = todoListId;
        entity.CategoryId = categoryId;

        await _uow.Repository<TodoItem>().AddAsync(entity);
        await _uow.SaveChangesAsync();
        return entity.ToDto();
    }

    public async Task UpdateAsync(int id, TodoItemUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Поле 'Title' обязательно для заполнения.");

        var repo = _uow.Repository<TodoItem>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Задача с ID {id} не найдена.");

        int? categoryId = dto.CategoryId;
        if (!categoryId.HasValue || categoryId.Value <= 0)
        {
            categoryId = entity.CategoryId
                         ?? await _db.Categories.Select(c => (int?)c.Id).FirstOrDefaultAsync();
        }
        else if (!await _db.Categories.AnyAsync(c => c.Id == categoryId.Value))
        {
            throw new ValidationException($"Категория с ID {categoryId} не найдена.");
        }

        dto.UpdateEntity(entity);
        entity.CategoryId = categoryId;

        await repo.UpdateAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repo = _uow.Repository<TodoItem>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Задача с ID {id} не найдена.");

        await repo.DeleteAsync(entity);
        await _uow.SaveChangesAsync();
    }
}