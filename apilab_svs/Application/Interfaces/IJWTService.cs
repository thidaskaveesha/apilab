using System.Security.Claims;

namespace apilab_svs.Application.Interfaces
{
    public interface IJWTService
    {
        public string GenerateToken(string userId, string username, string role);
        public ClaimsPrincipal? ValidateToken(string token);
    }
}
