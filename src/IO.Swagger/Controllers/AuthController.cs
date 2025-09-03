using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace IO.Swagger.Controllers
{
    /// <summary>
    /// Authentication controller for issuing JWT tokens (local testing).
    /// </summary>
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="configuration">Application configuration</param>
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Issue a JWT for local testing
        /// </summary>
        /// <param name="request">Username and TTL (seconds)</param>
        /// <returns>JWT Bearer token</returns>
        /// <remarks>
        /// Issues a JWT (HS256) with subject = username and expires in ttlSeconds.
        /// Uses Jwt:Issuer, Jwt:Audience, and Jwt:Key from configuration.
        /// </remarks>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [AllowAnonymous]
        [Route("/bareltech/MathOperationsAPI/1.0.0/auth/token")]
        [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult IssueToken([FromBody] TokenRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || request.TtlSeconds <= 0)
            {
                return BadRequest(new { error = "username and ttlSeconds are required" });
            }

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var key = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key))
            {
                return StatusCode(500, new { error = "Missing Jwt:Key configuration" });
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddSeconds(request.TtlSeconds);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, request.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expires,
                signingCredentials: credentials);
            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return Ok(new TokenResponse
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresIn = request.TtlSeconds
            });
        }
    }

    /// <summary>
    /// Token request payload.
    /// </summary>
    public class TokenRequest
    {
        /// <summary>
        /// Username to bind the token to.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Token time-to-live in seconds.
        /// </summary>
        public int TtlSeconds { get; set; }
    }

    /// <summary>
    /// Token response payload.
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// The access token string.
        /// </summary>
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        /// <summary>
        /// Token type (typically "Bearer").
        /// </summary>
        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        /// <summary>
        /// Expiration in seconds.
        /// </summary>
        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
    }
}
