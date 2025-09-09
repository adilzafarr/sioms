using SIOMS.Models;

namespace SIOMS.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Authenticates a user with username and password
        /// </summary>
        /// <param name="request">Login request containing username and password</param>
        /// <returns>Authentication response with token if successful</returns>
        Task<ApiResponse<AuthResponse>> LoginAsync(AuthRequest request);

        /// <summary>
        /// Registers a new user
        /// </summary>
        /// <param name="request">Signup request containing username and password</param>
        /// <returns>Authentication response with token if successful</returns>
        Task<ApiResponse<AuthResponse>> SignupAsync(AuthRequest request);

        /// <summary>
        /// Validates a JWT token and returns user information
        /// </summary>
        /// <param name="token">The JWT token to validate</param>
        /// <returns>User information if token is valid, null otherwise</returns>
        Task<UserInfo?> ValidateTokenAsync(string token);

        /// <summary>
        /// Refreshes an existing JWT token
        /// </summary>
        /// <param name="token">The current JWT token</param>
        /// <returns>New authentication response with refreshed token</returns>
        Task<ApiResponse<AuthResponse>> RefreshTokenAsync(string token);
        Task<ApiResponse<IEnumerable<User>>> GetAllUsersAsync();
        Task<ApiResponse<User>> GetUserByIdAsync(int userId);
        Task<ApiResponse<bool>> AssignRoleAsync(int userId, int roleId);
        Task<ApiResponse<bool>> AssignWarehouseManagerAsync(int userId, int warehouseId);
        Task<ApiResponse<IEnumerable<User>>> GetWarehouseManagersAsync();
    }
}