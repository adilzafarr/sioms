using SIOMS.Data.Interfaces;
using SIOMS.Data.Configuration;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SIOMS.Data.Repositories
{
    public class AuthRepository : BaseRepository<User>, IAuthRepository
    {
        public AuthRepository(IConfiguration configuration, IRepositoryConfiguration<User> repositoryConfiguration)
            : base(configuration, repositoryConfiguration)
        {
        }

        // Implement IBaseRepository methods by delegating to existing methods for backward compatibility
        public new async Task<User?> GetByIdAsync(int id) => await GetUserByIdAsync(id);
        public new async Task<IEnumerable<User>> GetAllAsync() => await GetAllUsersAsync();
        public new async Task<User> CreateAsync(User entity) => await CreateUserAsync(entity);
        public new async Task<bool> ExistsAsync(int id) => await UserExistsAsync((await GetUserByIdAsync(id))?.Username ?? "");

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.GetByUsername, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Be explicit about type/size to avoid AddWithValue pitfalls
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Username, SqlDbType.VarChar, 255).Value = username;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),          // u.id
                    Username = reader.GetString(1),   // u.username
                    PasswordHash = reader.GetString(2),// u.passwordhash
                    Role = reader.GetString(3)        // r.role (role name)
                };
            }

            return null;
        }


        public async Task<User?> GetUserByIdAsync(int userId)
        {
            if (userId <= 0)
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.GetById, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.UserId, SqlDbType.Int).Value = userId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),           // u.id
                    Username = reader.GetString(1),    // u.username
                    PasswordHash = reader.GetString(2),// u.passwordhash
                    Role = reader.GetString(3)         // r.role (role name)
                };
            }

            return null;
        }


        public async Task<User> CreateUserAsync(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrEmpty(user.Username))
                throw new ArgumentException("Username cannot be null or empty", nameof(user));

            if (string.IsNullOrEmpty(user.PasswordHash))
                throw new ArgumentException("Password hash cannot be null or empty", nameof(user));

            if (!int.TryParse(user.Role, out var roleId))
                throw new ArgumentException("Role must be a valid roleId integer as string", nameof(user.Role));

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.Create, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Username, SqlDbType.VarChar, 255).Value = user.Username;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Password, SqlDbType.VarChar, 255).Value = user.PasswordHash;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.RoleId, SqlDbType.Int).Value = roleId;

            await connection.OpenAsync();
            var insertedId = (int)await command.ExecuteScalarAsync();

            user.Id = insertedId;
            return user;
        }


        public async Task<bool> UserExistsAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.Exists, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Username, SqlDbType.VarChar, 255).Value = username;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            // Handles SQL bit (0/1), DBNull, etc.
            return result != null && Convert.ToBoolean(result);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.GetAll, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),          // u.id
                    Username = reader.GetString(1),   // u.username
                    PasswordHash = reader.GetString(2),// u.passwordhash
                    Role = reader.GetString(3)        // r.role (role name)
                });
            }

            return users;
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, int roleId)
        {
            if (userId <= 0 || roleId <= 0)
                return false;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.UpdateRole, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.UserId, SqlDbType.Int).Value = userId;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.RoleId, SqlDbType.Int).Value = roleId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                var rowsAffected = reader.GetInt32("RowsAffected");
                return rowsAffected > 0;
            }

            return false;
        }

        public async Task<int?> GetRoleIdByNameAsync(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return null;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.User.GetRoleByName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.RoleName, SqlDbType.VarChar, 100).Value = roleName;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : null;
        }

        public async Task<bool> AssignWarehouseManagerAsync(int userId, int warehouseId)
        {
            if (userId <= 0 || warehouseId <= 0)
                return false;

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.Warehouse.AssignManager, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.UserId, SqlDbType.Int).Value = userId;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.WarehouseId, SqlDbType.Int).Value = warehouseId;

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

            if (await reader.ReadAsync())
            {
                var rowsAffected = reader.GetInt32("RowsAffected");
                return rowsAffected > 0;
            }

            return false;
        }

        public async Task<IEnumerable<User>> GetWarehouseManagersAsync()
        {
            var users = new List<User>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(DbKeys.StoredProcedures.Warehouse.GetWarehouseManager, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),          // u.id
                    Username = reader.GetString(1),   // u.username
                    PasswordHash = reader.GetString(2),// u.passwordhash
                    Role = reader.GetString(3)        // r.role (role name)
                });
            }

            return users;
        }

        public async Task<bool> RoleExistsAsync(int roleId)
        {
            if (roleId <= 0)
                return false;

            try
            {
                // Temporary implementation using inline SQL until stored procedure is created
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SELECT CAST(CASE WHEN EXISTS(SELECT 1 FROM Roles WHERE Id = @RoleId) THEN 1 ELSE 0 END AS BIT)", connection);

                command.Parameters.Add(DbKeys.StoredProcedures.Parameters.RoleId, SqlDbType.Int).Value = roleId;

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();

                return result != null && Convert.ToBoolean(result);
            }
            catch (Exception)
            {
                // For now, assume common role IDs exist (1-4 are typical role IDs)
                // This is a temporary fallback until the stored procedure is created
                return roleId >= 1 && roleId <= 4;
            }
        }
    }
}