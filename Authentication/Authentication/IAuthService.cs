using Microsoft.AspNetCore.Identity.Data;
using Authentication.DTOs;

namespace Authentication.Authentication
{
    public interface IAuthService
    {
        Task<UserResponseDTO> RegisterAsync(RegisterRequestDTO request);

        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);

        Task<UserResponseDTO> GetCurrentUserAsync(long id);
    }
}
