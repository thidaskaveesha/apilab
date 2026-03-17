namespace apilab_svs.Application.DTOs
{
    public class VerifyUserRequest
    {
        public string Username { get; set; }
        public string JwtToken { get; set; }
        public string? Userrole { get; set; }
    }
}
