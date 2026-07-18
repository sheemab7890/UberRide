using Authentication.Authentication;
using Authentication.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {

        // Business logic for authentication
        private readonly IAuthService _authService;

        // Read user information from JWT
        private readonly IJwtService _jwtService;

        public AuthController(
            IAuthService authService,
            IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        // Register a new user
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO request)
        {
            return Ok(await _authService.RegisterAsync(request));
        }

        // Login user and return JWT
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            return Ok(await _authService.LoginAsync(request));
        }

        // Get currently logged-in user
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            // To access the current request
            //var user = HttpContext.User;  if we want the user in controller 

            // Read User Id from JWT
            long id = _jwtService.GetUserId(User);

            // Fetch current user details
            return Ok(await _authService.GetCurrentUserAsync(id));
        }

    }
}


/*

Complete Flow

1. Client sends request
GET /api/auth/me

Authorization: Bearer eyJhbGc...

2. Authentication Middleware runs
app.UseAuthentication();

It:

Reads the Authorization header.
Extracts the JWT.
Validates:
Signature
Expiry
Issuer
Audience

If valid...

3. Middleware creates ClaimsPrincipal

Suppose the JWT contains

{
    "sub":"5",
    "email":"rahul@gmail.com",
    "role":"Rider"
}

The middleware creates

ClaimsPrincipal

containing

sub = 5
email = rahul@gmail.com
role = Rider
4. ASP.NET stores it

Internally

HttpContext.User = claimsPrincipal;

5. Controller executes

Now your controller runs.

When you write

User

it is actually

HttpContext.User
Therefore

This

long id = _jwtService.GetUserId(User);

is actually

long id = _jwtService.GetUserId(HttpContext.User);

Both are identical.


 */
