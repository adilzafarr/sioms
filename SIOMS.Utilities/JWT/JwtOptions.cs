namespace SIOMS.Utilities
{
    /// <summary>
    /// Configuration options for JWT token generation and validation
    /// </summary>
    public class JwtOptions
    {
        /// <summary>
        /// The secret key used for signing JWT tokens
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// The issuer of the JWT token
        /// </summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// The audience for the JWT token
        /// </summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// Token expiration time in minutes
        /// </summary>
        public int ExpirationMinutes { get; set; } = 60;
    }
}