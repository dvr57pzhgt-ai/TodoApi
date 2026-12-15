namespace TodoApi.Models;

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }

    public int TodoListId { get; set; }
    public TodoList TodoList { get; set; } = null!;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}