namespace TodoApi.DTOs;

public class TodoItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public int TodoListId { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
}

public class TodoItemCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int? TodoListId { get; set; }
    public int? CategoryId { get; set; }
}

public class TodoItemUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
    public int? CategoryId { get; set; }
}