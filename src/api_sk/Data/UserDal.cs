using System.Data;
using System.Data.SqlClient;

namespace api_sk.Data;

public class UserDal(IConfiguration configuration) : IUserDal
{
    public string ConnectionString { get; } = configuration.GetConnectionString("usersDb");

    public async Task<int> CreateUserAsync(User user)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("usp_AddUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@CreateDateTime", user.CreateDateTime);

                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
        }
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("usp_DeleteUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", userId);

                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        var users = new List<User>();

        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("usp_GetAllUsers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var user = new User
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            UserName = reader["UserName"]?.ToString(),
                            Password = reader["Password"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            CreateDateTime = reader["CreateDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreateDateTime"]),
                            CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : Convert.ToInt32(reader["CreatedBy"]),
                            UpdatedDateTime = reader["UpdatedDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDateTime"]),
                            UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : Convert.ToInt32(reader["UpdatedBy"])
                        };

                        users.Add(user);
                    }
                }
            }
        }
        return users;
    }


    public async Task<User> GetUserBasedOnIdAsync(int userId)
    {
        User user = null;

        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("usp_GetUserById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", userId);

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        user = new User
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            UserName = reader["UserName"]?.ToString(),
                            Password = reader["Password"]?.ToString(),
                            Email = reader["Email"]?.ToString(),
                            CreateDateTime = reader["CreateDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreateDateTime"]),
                            CreatedBy = reader["CreatedBy"] == DBNull.Value ? null : Convert.ToInt32(reader["CreatedBy"]),
                            UpdatedDateTime = reader["UpdatedDateTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDateTime"]),
                            UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : Convert.ToInt32(reader["UpdatedBy"])
                        };
                    }
                }
            }
        }

        return user;
    }

    public async Task<bool> UpdateUserAsync(User user, int userId)
    {
        using (SqlConnection con = new SqlConnection(ConnectionString))
        {
            await con.OpenAsync();

            using (SqlCommand cmd = new SqlCommand("usp_UpdateUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@UpdatedDateTime", user.UpdatedDateTime);
                cmd.Parameters.AddWithValue("@UpdatedBy", user.UpdatedBy);

                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }
    }
}

