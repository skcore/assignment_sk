
namespace api_sk.Repositories;

public class UserRepository(IUserDal userDal) : IUserRepository
{
    public async Task<int> CreateUserAsync(User user)
    {
       return await userDal.CreateUserAsync(user);
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
      return await userDal.DeleteUserAsync(userId);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await userDal.GetAllUsersAsync();
    }

    public async Task<User> GetUserBasedOnIdAsync(int userId)
    {
        return await userDal.GetUserBasedOnIdAsync(userId);
    }

    public async Task<bool> UpdateUserAsync(User user, int userId)
    {
       return await userDal.UpdateUserAsync(user, userId);
    }
}

