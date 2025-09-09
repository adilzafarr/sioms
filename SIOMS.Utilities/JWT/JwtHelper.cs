using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SIOMS.Utilities
{
    public static class JwtHelper
    {
        /// <summary>
        /// Generates a JWT token for the specified user
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <param name="username">The user's username</param>
        /// <param name="role">The user's role</param>
        /// <param name="secretKey">The JWT secret key</param>
        /// <param name="issuer">The JWT issuer</param>
        /// <param name="audience">The JWT audience</param>
        /// <param name="expirationMinutes">Token expiration time in minutes (default: 60)</param>
        /// <returns>A tuple containing the JWT token and expiration date</returns>
        public static (string Token, DateTime Expiration) GenerateJwtToken(
            int userId,
            string username,
            string role,
            string secretKey,
            string issuer,
            string audience,
            int expirationMinutes = 60)
        {
            if (string.IsNullOrEmpty(secretKey))
                throw new ArgumentException("Secret key cannot be null or empty", nameof(secretKey));

            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("Username cannot be null or empty", nameof(username));

            if (string.IsNullOrEmpty(role))
                throw new ArgumentException("Role cannot be null or empty", nameof(role));

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey);
            var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role),
                    new Claim(JwtKeys.UserId, userId.ToString()),
                    new Claim(JwtKeys.Username, username),
                    new Claim(JwtKeys.Role, role)
                }),
                Expires = expiration,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return (tokenString, expiration);
        }

        /// <summary>
        /// Validates a JWT token and extracts claims
        /// </summary>
        /// <param name="token">The JWT token to validate</param>
        /// <param name="secretKey">The JWT secret key</param>
        /// <param name="issuer">The expected issuer</param>
        /// <param name="audience">The expected audience</param>
        /// <returns>ClaimsPrincipal if valid, null if invalid</returns>
        public static ClaimsPrincipal? ValidateJwtToken(string token, string secretKey, string issuer, string audience)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            if (string.IsNullOrEmpty(secretKey))
                return null;

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(secretKey);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = !string.IsNullOrEmpty(issuer),
                    ValidIssuer = issuer,
                    ValidateAudience = !string.IsNullOrEmpty(audience),
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Extracts user information from JWT claims
        /// </summary>
        /// <param name="principal">The claims principal</param>
        /// <returns>A tuple containing userId, username, and role</returns>
        public static (int UserId, string Username, string Role)? ExtractUserInfo(ClaimsPrincipal principal)
        {
            if (principal?.Identity?.IsAuthenticated != true)
                return null;

            var userIdClaim = principal.FindFirst(JwtKeys.UserId)?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = principal.FindFirst(JwtKeys.Username)?.Value ?? principal.FindFirst(ClaimTypes.Name)?.Value;
            var role = principal.FindFirst(JwtKeys.Role)?.Value ?? principal.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(role))
            {
                return null;
            }

            return (userId, username, role);
        }
    }
}