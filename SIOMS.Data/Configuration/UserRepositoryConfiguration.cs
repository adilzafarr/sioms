using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SIOMS.Data.Configuration
{
    /// <summary>
    /// Repository configuration for User entity
    /// </summary>
    public class UserRepositoryConfiguration : IRepositoryConfiguration<User>
    {
        public string GetByIdStoredProcedure => DbKeys.StoredProcedures.User.GetById;
        public string GetAllStoredProcedure => DbKeys.StoredProcedures.User.GetAll;
        public string CreateStoredProcedure => DbKeys.StoredProcedures.User.Create;
        public string IdParameterName => DbKeys.StoredProcedures.Parameters.UserId;

        public User MapFromReader(SqlDataReader reader)
        {
            return new User
            {
                Id = reader.GetInt32(0),          // u.id
                Username = reader.GetString(1),   // u.username
                PasswordHash = reader.GetString(2),// u.passwordhash
                Role = reader.GetString(3)        // r.role (role name)
            };
        }

        public void AddCreateParameters(SqlCommand command, User entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrEmpty(entity.Username))
                throw new ArgumentException("Username cannot be null or empty", nameof(entity));

            if (string.IsNullOrEmpty(entity.PasswordHash))
                throw new ArgumentException("Password hash cannot be null or empty", nameof(entity));

            if (!int.TryParse(entity.Role, out var roleId))
                throw new ArgumentException("Role must be a valid roleId integer as string", nameof(entity.Role));

            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Username, SqlDbType.VarChar, 255).Value = entity.Username;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.Password, SqlDbType.VarChar, 255).Value = entity.PasswordHash;
            command.Parameters.Add(DbKeys.StoredProcedures.Parameters.RoleId, SqlDbType.Int).Value = roleId;
        }
    }
}