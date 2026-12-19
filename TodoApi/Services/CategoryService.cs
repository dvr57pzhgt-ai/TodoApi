using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Mappings;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    private readonly IUnitOfWork _uow;

    public CategoryService(AppDbContext db, IUnitOfWork uow)
    {
        _db = db;
        _uow = uow;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var items = await _db.Categories.AsNoTracking().ToListAsync();
        return items.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var c = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"Категория с ID {id} не найдена.");
        return new CategoryDto { Id = c.Id, Name = c.Name };
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Поле 'Name' обязательно для заполнения.");

        var entity = dto.ToEntity();
        await _uow.Repository<Category>().AddAsync(entity);
        await _uow.SaveChangesAsync();
        return entity.ToDto();
    }

    public async Task UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var repo = _uow.Repository<Category>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Категория с ID {id} не найдена.");

        dto.UpdateEntity(entity);
        await repo.UpdateAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repo = _uow.Repository<Category>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Категория с ID {id} не найдена.");

        await repo.DeleteAsync(entity);
        await _uow.SaveChangesAsync();
    }
}