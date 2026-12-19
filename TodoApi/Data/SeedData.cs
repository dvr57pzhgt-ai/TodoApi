using TodoApi.Models;

namespace TodoApi.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { Name = "Алексей Иванов", Email = "alexey@example.com" },
                new User { Name = "Мария Петрова", Email = "maria@example.com" },
                new User { Name = "Дмитрий Сидоров", Email = "dmitry@example.com" },
                new User { Name = "Елена Козлова", Email = "elena@example.com" },
                new User { Name = "Иван Новиков", Email = "ivan@example.com" }
            );
            await db.SaveChangesAsync();
        }

        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { Name = "Работа" },
                new Category { Name = "Личное" },
                new Category { Name = "Учёба" },
                new Category { Name = "Дом" },
                new Category { Name = "Здоровье" }
            );
            await db.SaveChangesAsync();
        }

        if (!db.TodoLists.Any())
        {
            var userIds = db.Users.Select(u => u.Id).Take(5).ToList();
            db.TodoLists.AddRange(
                new TodoList { Title = "Рабочие задачи", CreatedAt = new DateTime(2025, 1, 10), UserId = userIds[0] },
                new TodoList { Title = "Домашние дела", CreatedAt = new DateTime(2025, 1, 11), UserId = userIds[1] },
                new TodoList { Title = "Учебный план", CreatedAt = new DateTime(2025, 1, 12), UserId = userIds[2] },
                new TodoList { Title = "Покупки", CreatedAt = new DateTime(2025, 1, 13), UserId = userIds[3] },
                new TodoList { Title = "Спорт и здоровье", CreatedAt = new DateTime(2025, 1, 14), UserId = userIds[4] }
            );
            await db.SaveChangesAsync();
        }

        if (!db.TodoItems.Any())
        {
            var listIds = db.TodoLists.Select(tl => tl.Id).Take(5).ToList();
            var categoryIds = db.Categories.Select(c => c.Id).Take(5).ToList();

            db.TodoItems.AddRange(
                new TodoItem { Title = "Подготовить отчёт", Description = "Квартальный отчёт", IsCompleted = false, DueDate = new DateTime(2025, 2, 1), TodoListId = listIds[0], CategoryId = categoryIds[0] },
                new TodoItem { Title = "Купить продукты", Description = "Молоко, хлеб, яйца", IsCompleted = true, DueDate = new DateTime(2025, 1, 20), TodoListId = listIds[3], CategoryId = categoryIds[1] },
                new TodoItem { Title = "Прочитать главу", Description = "Глава 3 учебника", IsCompleted = false, DueDate = new DateTime(2025, 1, 25), TodoListId = listIds[2], CategoryId = categoryIds[2] },
                new TodoItem { Title = "Починить кран", Description = "На кухне", IsCompleted = false, DueDate = new DateTime(2025, 1, 30), TodoListId = listIds[1], CategoryId = categoryIds[3] },
                new TodoItem { Title = "Пробежка 5 км", Description = "Утренняя пробежка", IsCompleted = true, DueDate = new DateTime(2025, 1, 18), TodoListId = listIds[4], CategoryId = categoryIds[4] }
            );
            await db.SaveChangesAsync();
        }
    }
}