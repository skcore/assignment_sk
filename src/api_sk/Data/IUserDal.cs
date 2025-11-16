namespace api_sk.Data;

public interface IUserDal
{
    Task<int> CreateUserAsync(User user);
    Task<User> GetUserBasedOnIdAsync(int userId);
    Task<bool> UpdateUserAsync(User user, int userId);
    Task<bool> DeleteUserAsync(int userId);
    Task<IEnumerable<User>> GetAllUsersAsync();

}

