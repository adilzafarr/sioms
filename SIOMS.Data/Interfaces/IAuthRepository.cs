using SIOMS.Models;

namespace SIOMS.Data.Interfaces
{
    public interface IAuthRepository : IBaseRepository<User>
    {
        /// <summary>
        /// Retrieves a user by username
        /// </summary>
        /// <param name="username">The username to search for</param>
        /// <returns>User if found, null otherwise</returns>
        Task<User?> GetUserByUsernameAsync(string username);

        /// <summary>
        /// Creates a new user in the database
        /// </summary>
        /// <param name="user">The user to create</param>
        /// <returns>The created user with assigned ID</returns>
        Task<User> CreateUserAsync(User user);

        /// <summary>
        /// Checks if a user with the specified username already exists
        /// </summary>
        /// <param name="username">The username to check</param>
        /// <returns>True if user exists, false otherwise</returns>
        Task<bool> UserExistsAsync(string username);

        /// <summary>
        /// Retrieves a user by ID - inherited from IBaseRepository as GetByIdAsync
        /// </summary>
        /// <param name="userId">The user ID to search for</param>
        /// <returns>User if found, null otherwise</returns>
        Task<User?> GetUserByIdAsync(int userId);

        /// <summary>
        /// Retrieves all users with their role information - inherited from IBaseRepository as GetAllAsync
        /// </summary>
        /// <returns>List of all users</returns>
        Task<IEnumerable<User>> GetAllUsersAsync();

        /// <summary>
        /// Updates a user's role
        /// </summary>
        /// <param name="userId">The user ID to update</param>
        /// <param name="roleId">The new role ID</param>
        /// <returns>True if successful, false otherwise</returns>
        Task<bool> UpdateUserRoleAsync(int userId, int roleId);

        /// <summary>
        /// Gets role ID by role name
        /// </summary>
        /// <param name="roleName">The role name to search for</param>
        /// <returns>Role ID if found, null otherwise</returns>
        Task<int?> GetRoleIdByNameAsync(string roleName);

        /// <summary>
        /// Checks if a role with the specified ID exists
        /// </summary>
        /// <param name="roleId">The role ID to check</param>
        /// <returns>True if role exists, false otherwise</returns>
        Task<bool> RoleExistsAsync(int roleId);

        /// <summary>
        /// Assigns a user as manager of a warehouse
        /// </summary>
        /// <param name="userId">The user ID to assign as manager</param>
        /// <param name="warehouseId">The warehouse ID to assign manager to</param>
        /// <returns>True if successful, false otherwise</returns>
        Task<bool> AssignWarehouseManagerAsync(int userId, int warehouseId);

        /// <summary>
        /// Retrieves all users who are warehouse managers
        /// </summary>
        /// <returns>List of users who manage warehouses</returns>
        Task<IEnumerable<User>> GetWarehouseManagersAsync();
    }
}