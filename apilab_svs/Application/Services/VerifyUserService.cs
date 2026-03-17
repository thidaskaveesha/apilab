using apilab_svs.Application.DTOs;
using apilab_svs.Application.Interfaces;
using apilab_svs.Infrastructure.Data;
using System.Security.Claims;

namespace apilab_svs.Application.Services
{
    public class VerifyUserService : IVerifyUser
    {
        private readonly JWTService _jwtService;
        private readonly IUserRepository _userRepository;

        public VerifyUserService(JWTService jwtService, IUserRepository userRepository)
        {
            _jwtService = jwtService;
            _userRepository = userRepository;
        }

        public async Task<bool> VerifyUser(VerifyUserRequest request)
        {
            var principal = _jwtService.ValidateToken(request.JwtToken);

            bool isUserRoleMatched =  await _userRepository.VerifyUserRole(request.Username, request.Userrole);

            if (principal == null)
                return false;

            var usernameFromToken = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (usernameFromToken == null)
                return false;

            return usernameFromToken == request.Username && isUserRoleMatched;
        }
    }
}
