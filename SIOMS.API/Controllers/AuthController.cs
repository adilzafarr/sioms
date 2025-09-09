using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SIOMS.Services.Interfaces;
using SIOMS.Models;
using SIOMS.Utilities;

namespace SIOMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>Authentication response with JWT token</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] AuthRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid input data",
                        Data = null
                    });
                }

                _logger.LogInformation("Login attempt for username: {Username}", request.Username);

                var response = await _authService.LoginAsync(request);

                if (response.Success)
                {
                    _logger.LogInformation("Successful login for username: {Username}", request.Username);
                    return Ok(response);
                }
                else
                {
                    _logger.LogWarning("Failed login attempt for username: {Username}. Reason: {Message}",
                        request.Username, response.Message);
                    return Unauthorized(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login for username: {Username}", request?.Username);
                return StatusCode(500, new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Registers a new user and returns a JWT token
        /// </summary>
        /// <param name="request">Registration details</param>
        /// <returns>Authentication response with JWT token</returns>
        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> Signup([FromBody] AuthRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "Invalid input data",
                        Data = null
                    });
                }

                _logger.LogInformation("Signup attempt for username: {Username}", request.Username);

                var response = await _authService.SignupAsync(request);

                if (response.Success)
                {
                    _logger.LogInformation("Successful signup for username: {Username}", request.Username);
                    return CreatedAtAction(nameof(Login), response);
                }
                else
                {
                    _logger.LogWarning("Failed signup attempt for username: {Username}. Reason: {Message}",
                        request.Username, response.Message);
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during signup for username: {Username}", request?.Username);
                return StatusCode(500, new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Validates the current JWT token and returns user information
        /// </summary>
        /// <returns>User information if token is valid</returns>
        [HttpGet("validate")]
        [Authorize]
        public async Task<ActionResult<UserInfo>> ValidateToken()
        {
            try
            {
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                {
                    return Unauthorized(new { message = "No valid token provided" });
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                var userInfo = await _authService.ValidateTokenAsync(token);

                if (userInfo == null)
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                return Ok(userInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during token validation");
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Refreshes an existing JWT token
        /// </summary>
        /// <returns>New authentication response with refreshed token</returns>
        [HttpPost("refresh")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<AuthResponse>>> RefreshToken()
        {
            try
            {
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                {
                    return Unauthorized(new ApiResponse<AuthResponse>
                    {
                        Success = false,
                        Message = "No valid token provided",
                        Data = null
                    });
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                var response = await _authService.RefreshTokenAsync(token);

                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return Unauthorized(response);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during token refresh");
                return StatusCode(500, new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "An internal server error occurred",
                    Data = null
                });
            }
        }

        /// <summary>
        /// Gets the current authenticated user's information
        /// </summary>
        /// <returns>Current user information</returns>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserInfo>> GetCurrentUser()
        {
            try
            {
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                {
                    return Unauthorized(new { message = "No valid token provided" });
                }

                var token = authHeader.Substring("Bearer ".Length).Trim();
                var userInfo = await _authService.ValidateTokenAsync(token);

                if (userInfo == null)
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                return Ok(userInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting current user");
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Gets all users in the system (Admin only)
        /// </summary>
        /// <returns>List of all users</returns>
        [HttpGet("users")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            try
            {
                _logger.LogInformation("Getting all users");
                var response = await _authService.GetAllUsersAsync();
                if (response.Success)
                {
                    return Ok(response.Data);
                }
                else
                {
                    return BadRequest(new { message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all users");
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Gets a specific user by ID (Admin only)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User information</returns>
        [HttpGet("users/{id:int}")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }

                _logger.LogInformation("Getting user by ID: {UserId}", id);
                var response = await _authService.GetUserByIdAsync(id);

                if (response.Success && response.Data != null)
                {
                    return Ok(response.Data);
                }
                else if (!response.Success)
                {
                    return BadRequest(new { message = response.Message });
                }
                else
                {
                    return NotFound(new { message = "User not found" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user by ID: {UserId}", id);
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Assigns a role to a user (Admin only)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="request">Role assignment request</param>
        /// <returns>Success status</returns>
        [HttpPut("users/{id:int}/role")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult> AssignRole(int id, [FromBody] RoleAssignmentRequest request)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Invalid role data" });
                }

                _logger.LogInformation("Assigning role {RoleId} to user {UserId}", request.RoleId, id);
                var response = await _authService.AssignRoleAsync(id, request.RoleId);

                if (response.Success)
                {
                    return Ok(new { message = response.Message });
                }
                else
                {
                    return BadRequest(new { message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while assigning role to user {UserId}", id);
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Assigns a user as warehouse manager (Admin only)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="request">Warehouse manager assignment request</param>
        /// <returns>Success status</returns>
        [HttpPut("users/{id:int}/warehouse-manager")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult> AssignWarehouseManager(int id, [FromBody] WarehouseManagerAssignmentRequest request)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }

                if (!ModelState.IsValid || request?.WarehouseId <= 0)
                {
                    return BadRequest(new { message = "Invalid warehouse ID" });
                }

                _logger.LogInformation("Assigning user {UserId} as manager of warehouse {WarehouseId}", id, request.WarehouseId);
                var response = await _authService.AssignWarehouseManagerAsync(id, request.WarehouseId);

                if (response.Success)
                {
                    return Ok(new { message = response.Message });
                }
                else
                {
                    return BadRequest(new { message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while assigning warehouse manager for user {UserId}", id);
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }

        /// <summary>
        /// Gets all warehouse managers (Admin only)
        /// </summary>
        /// <returns>List of warehouse managers</returns>
        [HttpGet("warehouse-managers")]
        [Authorize (Roles = Roles.Admin)]
        public async Task<ActionResult<IEnumerable<User>>> GetWarehouseManagers()
        {
            try
            {
                _logger.LogInformation("Getting all warehouse managers");
                var response = await _authService.GetWarehouseManagersAsync();
                if (response.Success)
                {
                    return Ok(response.Data);
                }
                else
                {
                    return BadRequest(new { message = response.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting warehouse managers");
                return StatusCode(500, new { message = "An internal server error occurred" });
            }
        }
    }
}