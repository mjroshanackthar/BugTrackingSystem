using BugTrackingSystem.API.Helpers;
using BugTrackingSystem.API.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BugTrackingSystem.Tests.Helpers
{
    public static class TestHelpers
    {
        public static string GenerateJwtToken(User user, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            var secretKey = jwtSettings["Key"] ?? "TestSecretKeyForTestingPurposesOnly123456789";
            var issuer = jwtSettings["Issuer"] ?? "TestIssuer";
            var audience = jwtSettings["Audience"] ?? "TestAudience";

            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static User CreateTestUser(string email = "test@example.com", string role = "User")
        {
            return new User
            {
                Id = 1,
                Name = "Test User",
                Email = email,
                Role = role,
                PasswordHash = "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi",
                CreatedAt = DateTime.UtcNow
            };
        }

        public static User CreateTestAdmin()
        {
            return CreateTestUser("admin@example.com", "Admin");
        }

        public static Issue CreateTestIssue(int userId, string title = "Test Issue")
        {
            return new Issue
            {
                Id = 1,
                Title = title,
                Description = "Test description",
                Status = "Open",
                Priority = "Medium",
                CreatedById = userId,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
