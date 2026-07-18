using Authentication.DTOs;
using Authentication.Entity;
using Authentication.Entity.Enums;
using Authentication.Repository;

namespace Authentication.Authentication.Impl
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        private readonly IPasswordService _passwordService;

        private readonly IJwtService _jwtService;

        public AuthService(

            IUserRepository userRepository,

            IPasswordService passwordService,

            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        public async Task<UserResponseDTO> RegisterAsync(RegisterRequestDTO request)
        {
            if (await _userRepository.ExistsAsync(request.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash =
                    _passwordService.HashPassword(request.Password)
            }; // Create user to save in db

            user.Roles.Add(new UserRole
            {
                Role = Role.Rider
            }); // Assign Role as rider 

            await _userRepository.CreateAsync(user);

            return new UserResponseDTO
            {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Roles = user.Roles
                        .Select(x => x.Role.ToString())
                        .ToList()
             
            };
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                throw new Exception("Invalid Credentials");

            if (!_passwordService.VerifyPassword(
                    request.Password,
                    user.PasswordHash))
                throw new Exception("Invalid Credentials");

            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDTO
            {
                Token = token,

                ExpiresAt = DateTime.UtcNow.AddHours(1),
            };
        }

        public async Task<UserResponseDTO> GetCurrentUserAsync(long id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                throw new Exception("User not found");

            return new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Roles = user.Roles
                    .Select(x => x.Role.ToString())
                    .ToList()
            };
        }
    }
}
