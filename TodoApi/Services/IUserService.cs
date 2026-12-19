using TodoApi.DTOs;

namespace TodoApi.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(UserCreateDto dto);
    Task UpdateAsync(int id, UserUpdateDto dto);
    Task DeleteAsync(int id);
}