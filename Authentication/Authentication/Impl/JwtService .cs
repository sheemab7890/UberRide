using Authentication.Entity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Authentication.Authentication.Impl
{
    public class JwtService : IJwtService
    {
        // Read JWT settings from appsettings.json
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            // Convert secret key to bytes
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

            // Basic user information stored inside JWT
            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),   // User Id
            new(JwtRegisteredClaimNames.Email, user.Email),         // Email
            new(ClaimTypes.Name, user.Name)                         // Name
        };

            // Add all user roles to JWT
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Role.ToString()));
            }

            // Create JWT token
            var token = new JwtSecurityToken(

                issuer: _configuration["Jwt:Issuer"],      // Who created the token

                audience: _configuration["Jwt:Audience"],  // Who can use the token

                claims: claims,                            // User data

                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"])), // Expiry time

                signingCredentials:
                    new SigningCredentials(
                        new SymmetricSecurityKey(key),      // Secret key
                        SecurityAlgorithms.HmacSha256)      // Signing algorithm
            );

            // Convert JWT object to string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Get logged-in user's Id from JWT
        public long GetUserId(ClaimsPrincipal principal)
        {
            //return long.Parse(
            //    principal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        
            var id = principal.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrWhiteSpace(id))
                throw new UnauthorizedAccessException("User ID claim not found.");

            return long.Parse(id);
        }
        

        // Get logged-in user's Email from JWT
        public string GetEmail(ClaimsPrincipal principal)
        {
            return principal.FindFirstValue(JwtRegisteredClaimNames.Email)!;
        }

        // Get all roles from JWT
        public List<string> GetRoles(ClaimsPrincipal principal)
        {
            return principal.Claims
                .Where(x => x.Type == ClaimTypes.Role)
                .Select(x => x.Value)
                .ToList();
        }
    }
}
