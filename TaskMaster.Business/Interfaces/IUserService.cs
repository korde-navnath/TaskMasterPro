using TaskMaster.Contracts.Users;

namespace TaskMaster.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> CreateUserAsync(CreateUserDto dto);

        Task<UserResponseDto> GetByIdAsync(int id);

        Task<IEnumerable<UserResponseDto>> GetAllAsync();

        Task<UserResponseDto> UpdateUserAsync(int id, UpdateUserDto dto);

        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);

        Task<UserResponseDto> AdminUpdateUserAsync(int userId, AdminUpdateUserDto dto);

        Task DeleteUserAsync(int id);
    }
}
