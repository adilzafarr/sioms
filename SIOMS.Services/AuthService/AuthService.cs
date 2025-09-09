using SIOMS.Services.Interfaces;
using SIOMS.Data.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;
using Microsoft.Extensions.Options;

namespace SIOMS.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtOptions _jwtOptions;

        public AuthService(IAuthRepository authRepository, IOptions<JwtOptions> jwtOptions)
        {
            _authRepository = authRepository ?? throw new ArgumentNullException(nameof(authRepository));
            _jwtOptions = jwtOptions?.Value ?? throw new ArgumentNullException(nameof(jwtOptions));

            if (string.IsNullOrEmpty(_jwtOptions.Secret))
                throw new ArgumentException("JWT Secret not configured");
        }

        public async Task<ApiResponse<AuthResponse>> LoginAsync(AuthRequest request)
        {
            try
            {
                // Validate input
                if (request == null)
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid request",
                        Data = null
                    };

                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Username and password are required",
                        Data = null
                    };

                // Get user from database
                var user = await _authRepository.GetUserByUsernameAsync(request.Username);
                if (user == null)
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid username or password",
                        Data = null
                    };

                // Verify password
                if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid username or password",
                        Data = null
                    };

                // Generate JWT token
                var (token, expiration) = JwtHelper.GenerateJwtToken(
                    user.Id,
                    user.Username,
                    user.Role,
                    _jwtOptions.Secret,
                    _jwtOptions.Issuer,
                    _jwtOptions.Audience,
                    _jwtOptions.ExpirationMinutes);

                // ✅ Success
                return new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = "Login successful",
                    Data = new AuthResponse
                    {
                        Token = token,
                        TokenExpiration = expiration,
                        User = new UserInfo
                        {
                            Id = user.Id,
                            Username = user.Username,
                            Role = user.Role
                        }
                    }
                };
            }
            catch (Exception)
            {
                // ✅ Error
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An error occurred during login",
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<AuthResponse>> SignupAsync(AuthRequest request)
        {
            try
            {
                // Validate input
                if (request == null)
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid request",
                        Data = null
                    };

                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Username and password are required",
                        Data = null
                    };

                // Validate password strength
                if (!PasswordHelper.IsValidPassword(request.Password))
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Password must be at least 6 characters long",
                        Data = null
                    };

                // Check if user already exists
                if (await _authRepository.UserExistsAsync(request.Username))
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Username already exists",
                        Data = null
                    };

                // Hash password
                var hashedPassword = PasswordHelper.HashPassword(request.Password);

                // Create user
                var newUser = new User
                {
                    Username = request.Username,
                    PasswordHash = hashedPassword,
                    Role = Default.UserRole 
                };

                var createdUser = await _authRepository.CreateUserAsync(newUser);

                // Generate JWT token
                var (token, expiration) = JwtHelper.GenerateJwtToken(
                    createdUser.Id,
                    createdUser.Username,
                    createdUser.Role,
                    _jwtOptions.Secret,
                    _jwtOptions.Issuer,
                    _jwtOptions.Audience,
                    _jwtOptions.ExpirationMinutes);

                // ✅ Success response
                return new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = "Account created successfully",
                    Data = new AuthResponse
                    {
                        Token = token,
                        TokenExpiration = expiration,
                        User = new UserInfo
                        {
                            Id = createdUser.Id,
                            Username = createdUser.Username,
                            Role = createdUser.Role
                        }
                    }
                };
            }
            catch (Exception)
            {
                // ✅ Error response
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An error occurred during signup",
                    Data = null
                };
            }
        }

        public async Task<UserInfo?> ValidateTokenAsync(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return null;

                var principal = JwtHelper.ValidateJwtToken(token, _jwtOptions.Secret, _jwtOptions.Issuer, _jwtOptions.Audience);
                if (principal == null)
                    return null;

                var userInfo = JwtHelper.ExtractUserInfo(principal);
                if (userInfo == null)
                    return null;

                // Verify user still exists in database
                var user = await _authRepository.GetUserByIdAsync(userInfo.Value.UserId);
                if (user == null)
                    return null;

                return new UserInfo
                {
                    Id = user.Id,
                    Username = user.Username,
                    Role = user.Role
                };
            }
            catch
            {
                return null;
            }
        }

        public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(string token)
        {
            try
            {
                var userInfo = await ValidateTokenAsync(token);
                if (userInfo == null)
                {
                    return new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid token",
                        Data = null
                    };
                }

                // Generate new token
                var (newToken, expiration) = JwtHelper.GenerateJwtToken(
                    userInfo.Id,
                    userInfo.Username,
                    userInfo.Role,
                    _jwtOptions.Secret,
                    _jwtOptions.Issuer,
                    _jwtOptions.Audience,
                    _jwtOptions.ExpirationMinutes);

                return new ApiResponse<AuthResponse>
                {
                    Success = true,
                    Message = "Token refreshed successfully",
                    Data = new AuthResponse
                    {
                        Token = newToken,
                        TokenExpiration = expiration,
                        User = userInfo
                    }
                };
            }
            catch (Exception)
            {
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An error occurred during token refresh",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<User>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _authRepository.GetAllUsersAsync();
                return new ApiResponse<IEnumerable<User>>
                {
                    Success = true,
                    Message = "Users retrieved successfully",
                    Data = users
                };
            }
            catch (Exception)
            {
                // Log exception in production
                return new ApiResponse<IEnumerable<User>>
                {
                    Success = false,
                    Message = "An error occurred while fetching users",
                    Data = new List<User>() // return empty list instead of null if you prefer
                };
            }
        }


        public async Task<ApiResponse<User>> GetUserByIdAsync(int userId)
        {
            try
            {
                // Validate input
                if (userId <= 0)
                {
                    return new ApiResponse<User>
                    {
                        Success = false,
                        Message = "Invalid user ID",
                        Data = null
                    };
                }

                var user = await _authRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return new ApiResponse<User>
                    {
                        Success = false,
                        Message = "User not found",
                        Data = null
                    };
                }

                return new ApiResponse<User>
                {
                    Success = true,
                    Message = "User retrieved successfully",
                    Data = user
                };
            }
            catch (Exception)
            {
                // Log exception in production
                return new ApiResponse<User>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user",
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<bool>> AssignRoleAsync(int userId, int roleId)
        {
            try
            {
                // Input validation
                if (userId <= 0 || roleId <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid userId or roleId",
                        Data = false
                    };
                }

                // Check if user exists
                var user = await _authRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User not found",
                        Data = false
                    };
                }

                // Check if role exists
                var roleExists = await _authRepository.RoleExistsAsync(roleId);
                if (!roleExists)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Role does not exist",
                        Data = false
                    };
                }

                // Check if user already has this role
                if (int.TryParse(user.Role, out var currentRoleId) && currentRoleId == roleId)
                {
                    return new ApiResponse<bool>
                    {
                        Success = true,
                        Message = "User already has this role",
                        Data = true
                    };
                }

                // Update user role
                var updated = await _authRepository.UpdateUserRoleAsync(userId, roleId);
                return new ApiResponse<bool>
                {
                    Success = updated,
                    Message = updated ? "Role assigned successfully" : "Failed to assign role",
                    Data = updated
                };
            }
            catch (Exception)
            {
                // Log exception in production
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while assigning the role",
                    Data = false
                };
            }
        }


        public async Task<ApiResponse<bool>> AssignWarehouseManagerAsync(int userId, int warehouseId)
        {
            try
            {
                // Validate input
                if (userId <= 0 || warehouseId <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid userId or warehouseId",
                        Data = false
                    };
                }

                // Check if user exists
                var user = await _authRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User not found",
                        Data = false
                    };
                }

                // Business rule: Only assign warehouse manager role if user doesn't already have it
                var warehouseManagerRoleId = await _authRepository.GetRoleIdByNameAsync("Warehouse Manager");
                if (warehouseManagerRoleId.HasValue &&
                    !user.Role.Equals("Warehouse Manager", StringComparison.OrdinalIgnoreCase))
                {
                    // Assign the warehouse manager role
                    var roleAssigned = await _authRepository.UpdateUserRoleAsync(userId, warehouseManagerRoleId.Value);
                    if (!roleAssigned)
                    {
                        return new ApiResponse<bool>
                        {
                            Success = false,
                            Message = "Failed to assign Warehouse Manager role",
                            Data = false
                        };
                    }
                }

                // Assign user as warehouse manager
                var assigned = await _authRepository.AssignWarehouseManagerAsync(userId, warehouseId);
                return new ApiResponse<bool>
                {
                    Success = assigned,
                    Message = assigned ? "Warehouse Manager assigned successfully" : "Failed to assign Warehouse Manager",
                    Data = assigned
                };
            }
            catch (Exception)
            {
                // Log exception in production
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while assigning Warehouse Manager",
                    Data = false
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<User>>> GetWarehouseManagersAsync()
        {
            try
            {
                var managers = await _authRepository.GetWarehouseManagersAsync();
                return new ApiResponse<IEnumerable<User>>
                {
                    Success = true,
                    Message = "Warehouse Managers retrieved successfully",
                    Data = managers
                };
            }
            catch (Exception)
            {
                // Log exception in production
                return new ApiResponse<IEnumerable<User>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving Warehouse Managers",
                    Data = new List<User>() // safer than null
                };
            }
        }

    }
}