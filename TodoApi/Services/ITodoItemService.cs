using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoItemService
{
    Task<IEnumerable<TodoItemDto>> GetAllAsync();
    Task<TodoItemDto> GetByIdAsync(int id);
    Task<TodoItemDto> CreateAsync(TodoItemCreateDto dto);
    Task UpdateAsync(int id, TodoItemUpdateDto dto);
    Task DeleteAsync(int id);
}