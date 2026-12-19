using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoListService
{
    Task<IEnumerable<TodoListDto>> GetAllAsync();
    Task<TodoListDto> GetByIdAsync(int id);
    Task<TodoListDto> CreateAsync(TodoListCreateDto dto);
    Task UpdateAsync(int id, TodoListUpdateDto dto);
    Task DeleteAsync(int id);
}