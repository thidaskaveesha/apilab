using System.Data;
using Microsoft.Data.SqlClient;
using apilab_svs.Domain.Entities;
using apilab_svs.Application.Interfaces;
using apilab_svs.Infrastructure.Data;

namespace apilab_svs.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var query = "SELECT username, department, user_role, is_active FROM Users WHERE username = @Username";

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            var param = command.CreateParameter();
            param.ParameterName = "@Username";
            param.Value = username;
            command.Parameters.Add(param);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    Username = reader.IsDBNull(reader.GetOrdinal("username")) ? string.Empty : reader.GetString(reader.GetOrdinal("username")),
                    Department = reader.IsDBNull(reader.GetOrdinal("department")) ? string.Empty : reader.GetString(reader.GetOrdinal("department")),
                    UserRole = reader.IsDBNull(reader.GetOrdinal("user_role")) ? string.Empty : reader.GetString(reader.GetOrdinal("user_role")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("is_active"))
                };
            }

            return null;
        }

        public async Task<bool> VerifyUserRole(string username, string userrole)
        {
            var query = "SELECT user_role, is_active FROM Users WHERE username = @Username";

            using var connection = _context.CreateConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = query;

            var param = command.CreateParameter();
            param.ParameterName = "@Username";
            param.Value = username;
            command.Parameters.Add(param);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                string dbUserRole = reader.IsDBNull(reader.GetOrdinal("user_role")) ? string.Empty : reader.GetString(reader.GetOrdinal("user_role"));
                if (dbUserRole == userrole || dbUserRole == "admin")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
    }
}
