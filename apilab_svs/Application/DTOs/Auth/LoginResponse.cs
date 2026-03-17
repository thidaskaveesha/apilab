using apilab_svs.Domain.Entities;

namespace apilab_svs.Application.DTOs.Auth
{
    public class LoginResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public User? UserData { get; set; }
        public string? Token { get; set; }
    }
}
