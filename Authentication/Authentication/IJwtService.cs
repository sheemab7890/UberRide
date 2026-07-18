using Authentication.Entity;
using System.Security.Claims;

namespace Authentication.Authentication
{
    public interface IJwtService
    {
        string GenerateToken(User user);

        long GetUserId(ClaimsPrincipal principal);

        string GetEmail(ClaimsPrincipal principal);

        List<string> GetRoles(ClaimsPrincipal principal);
    }
}
