using api_sk.Dtos;

namespace api_sk.Services
{
    public interface IUserService
    {
        Task<UserDto> CreateUserAsync(UserDto user);
        Task<UserDto> GetUserBasedOnIdAsync(int userId);
        Task<bool> UpdateUserAsync(UserDto user, int userId);
        Task<bool> DeleteUserAsync(int userId);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
    }
}
