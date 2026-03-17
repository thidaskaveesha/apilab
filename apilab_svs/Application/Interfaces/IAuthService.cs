using apilab_svs.Application.DTOs.Auth;

namespace apilab_svs.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
    }
}
