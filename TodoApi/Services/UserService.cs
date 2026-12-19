using TodoApi.DTOs;
using TodoApi.Mappings;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    public UserService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _uow.Repository<User>().GetAllAsync();
        return users.Select(u => u.ToDto());
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var u = await _uow.Repository<User>().GetByIdAsync(id)
                ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");
        return u.ToDto();
    }

    public async Task<UserDto> CreateAsync(UserCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Поле 'Name' обязательно для заполнения.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ValidationException("Поле 'Email' обязательно для заполнения.");

        var entity = dto.ToEntity();
        await _uow.Repository<User>().AddAsync(entity);
        await _uow.SaveChangesAsync();
        return entity.ToDto();
    }

    public async Task UpdateAsync(int id, UserUpdateDto dto)
    {
        var repo = _uow.Repository<User>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");

        dto.UpdateEntity(entity);
        await repo.UpdateAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var repo = _uow.Repository<User>();
        var entity = await repo.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");

        await repo.DeleteAsync(entity);
        await _uow.SaveChangesAsync();
    }
}