namespace TodoApi.DTOs;

public class TodoListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public List<TodoItemDto> Items { get; set; } = new();
}

public class TodoListCreateDto
{
    public string Title { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class TodoListUpdateDto
{
    public string Title { get; set; } = string.Empty;
}