using api_sk.Dtos;
using AutoMapper;

namespace api_sk.Services
{
    public class UserService(IUserRepository userRepository, IMapper mapper, ILogger<UserService> logger) : IUserService
    {
        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            try
            {
                var user = mapper.Map<User>(userDto);
                
                var id = await userRepository.CreateUserAsync(user);
                if (id > 0)
                {
                    user.Id = id;
                    user.CreatedBy = id;
                }

                return mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                logger.LogInformation("Error in CreateUserAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                return await userRepository.DeleteUserAsync(userId);
            }
            catch (Exception ex)
            {
                logger.LogInformation("Error in DeleteUserAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            try
            {
                var users = await userRepository.GetAllUsersAsync();
                return mapper.Map<IEnumerable<UserDto>>(users);
            }
            catch (Exception ex)
            {
                logger.LogInformation("Error in GetAllUsersAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<UserDto> GetUserBasedOnIdAsync(int userId)
        {
            try
            {
                var user = await userRepository.GetUserBasedOnIdAsync(userId);
                return mapper.Map<UserDto>(user);
            }
            catch (Exception ex)
            {
                logger.LogInformation("Error in GetUserBasedOnIdAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> UpdateUserAsync(UserDto userDto, int userId)
        {
            try
            {
                var user = mapper.Map<User>(userDto);
                user.UpdatedBy = userId;
                user.UpdatedDateTime = DateTime.Now;
                return await userRepository.UpdateUserAsync(user, userId);
            }
            catch (Exception ex)
            {
                logger.LogInformation("Error in UpdateUserAsync: {Message}", ex.Message);
                throw;
            }
        }
    }
}
