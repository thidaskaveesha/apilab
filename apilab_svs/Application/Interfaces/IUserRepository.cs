using apilab_svs.Domain.Entities;

namespace apilab_svs.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);

        Task<bool> VerifyUserRole(string username, string userrole);
    }
}
