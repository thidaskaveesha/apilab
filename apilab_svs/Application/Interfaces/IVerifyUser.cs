using apilab_svs.Application.DTOs;

namespace apilab_svs.Application.Interfaces
{
    public interface IVerifyUser
    {
        // verify user by checking the provided JWT token against the username
        Task<bool> VerifyUser(VerifyUserRequest request);
    }
}
