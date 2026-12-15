using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using TodoApi.Models;

namespace TodoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<TodoList> TodoLists => Set<TodoList>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoList>()
            .HasOne(tl => tl.User)
            .WithMany(u => u.TodoLists)
            .HasForeignKey(tl => tl.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TodoItem>()
            .HasOne(ti => ti.TodoList)
            .WithMany(tl => tl.Items)
            .HasForeignKey(ti => ti.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TodoItem>()
            .HasOne(ti => ti.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(ti => ti.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Алексей Иванов", Email = "alexey@example.com" },
            new User { Id = 2, Name = "Мария Петрова", Email = "maria@example.com" },
            new User { Id = 3, Name = "Дмитрий Сидоров", Email = "dmitry@example.com" },
            new User { Id = 4, Name = "Елена Козлова", Email = "elena@example.com" },
            new User { Id = 5, Name = "Иван Новиков", Email = "ivan@example.com" }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Работа" },
            new Category { Id = 2, Name = "Личное" },
            new Category { Id = 3, Name = "Учёба" },
            new Category { Id = 4, Name = "Дом" },
            new Category { Id = 5, Name = "Здоровье" }
        );

        modelBuilder.Entity<TodoList>().HasData(
            new TodoList { Id = 1, Title = "Рабочие задачи", CreatedAt = new DateTime(2025, 1, 10), UserId = 1 },
            new TodoList { Id = 2, Title = "Домашние дела", CreatedAt = new DateTime(2025, 1, 11), UserId = 2 },
            new TodoList { Id = 3, Title = "Учебный план", CreatedAt = new DateTime(2025, 1, 12), UserId = 3 },
            new TodoList { Id = 4, Title = "Покупки", CreatedAt = new DateTime(2025, 1, 13), UserId = 4 },
            new TodoList { Id = 5, Title = "Спорт и здоровье", CreatedAt = new DateTime(2025, 1, 14), UserId = 5 }
        );

        modelBuilder.Entity<TodoItem>().HasData(
            new TodoItem { Id = 1, Title = "Подготовить отчёт", Description = "Квартальный отчёт", IsCompleted = false, DueDate = new DateTime(2025, 2, 1), TodoListId = 1, CategoryId = 1 },
            new TodoItem { Id = 2, Title = "Купить продукты", Description = "Молоко, хлеб, яйца", IsCompleted = true, DueDate = new DateTime(2025, 1, 20), TodoListId = 4, CategoryId = 2 },
            new TodoItem { Id = 3, Title = "Прочитать главу", Description = "Глава 3 учебника", IsCompleted = false, DueDate = new DateTime(2025, 1, 25), TodoListId = 3, CategoryId = 3 },
            new TodoItem { Id = 4, Title = "Починить кран", Description = "На кухне", IsCompleted = false, DueDate = new DateTime(2025, 1, 30), TodoListId = 2, CategoryId = 4 },
            new TodoItem { Id = 5, Title = "Пробежка 5 км", Description = "Утренняя пробежка", IsCompleted = true, DueDate = new DateTime(2025, 1, 18), TodoListId = 5, CategoryId = 5 }
        );
    }
}