using NineCafeWebApi.DTOs.Auth;

namespace NineCafeWebApi.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    }
}
