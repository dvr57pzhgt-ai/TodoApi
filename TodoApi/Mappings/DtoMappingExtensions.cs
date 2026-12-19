using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Mappings;

public static class DtoMappingExtensions
{
    public static CategoryDto ToDto(this Category c) => new()
    {
        Id = c.Id,
        Name = c.Name
    };

    public static Category ToEntity(this CategoryCreateDto dto) => new()
    {
        Name = dto.Name
    };

    public static void UpdateEntity(this CategoryUpdateDto dto, Category entity)
    {
        entity.Name = dto.Name;
    }

    public static UserDto ToDto(this User u) => new()
    {
        Id = u.Id,
        Name = u.Name,
        Email = u.Email
    };

    public static User ToEntity(this UserCreateDto dto) => new()
    {
        Name = dto.Name,
        Email = dto.Email
    };

    public static void UpdateEntity(this UserUpdateDto dto, User entity)
    {
        entity.Name = dto.Name;
        entity.Email = dto.Email;
    }

    public static TodoListDto ToDto(this TodoList tl) => new()
    {
        Id = tl.Id,
        Title = tl.Title,
        CreatedAt = tl.CreatedAt,
        UserId = tl.UserId,
        Items = tl.Items?.Select(i => new TodoItemDto
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            IsCompleted = i.IsCompleted,
            DueDate = i.DueDate,
            TodoListId = i.TodoListId,
            CategoryId = i.CategoryId
        }).ToList() ?? new()
    };

    public static TodoList ToEntity(this TodoListCreateDto dto) => new()
    {
        Title = dto.Title,
        UserId = dto.UserId,
        CreatedAt = DateTime.UtcNow
    };

    public static void UpdateEntity(this TodoListUpdateDto dto, TodoList entity)
    {
        entity.Title = dto.Title;
    }

    public static TodoItemDto ToDto(this TodoItem i) => new()
    {
        Id = i.Id,
        Title = i.Title,
        Description = i.Description,
        IsCompleted = i.IsCompleted,
        DueDate = i.DueDate,
        TodoListId = i.TodoListId,
        CategoryId = i.CategoryId,
        CategoryName = i.Category?.Name
    };

    public static TodoItem ToEntity(this TodoItemCreateDto dto) => new()
    {
        Title = dto.Title,
        Description = dto.Description,
        DueDate = dto.DueDate,
        TodoListId = dto.TodoListId ?? 0,
        CategoryId = dto.CategoryId,
        IsCompleted = false
    };

    public static void UpdateEntity(this TodoItemUpdateDto dto, TodoItem entity)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.IsCompleted = dto.IsCompleted;
        entity.DueDate = dto.DueDate;
        entity.CategoryId = dto.CategoryId;
    }
}