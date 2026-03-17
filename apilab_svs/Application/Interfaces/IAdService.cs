using apilab_svs.Application.DTOs;

namespace apilab_svs.Application.Interfaces
{
    public interface IAdService
    {
        public SeylanAdUser GetUserDetails(string samAccountName, string bindUsername = null, string bindPassword = null);
        public SeylanAdUser AuthenticateUser(string username, string password);
    }
}
