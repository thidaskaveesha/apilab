using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using apilab_svs.Application.DTOs.Auth;
using apilab_svs.Application.Interfaces;
using apilab_svs.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace apilab_svs.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ADService _adService;
        private readonly JWTService _jwtService;


        public AuthService(IUserRepository userRepository, ADService adService,
            JWTService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _adService = adService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Username and password are required"
                };
            }

            var username = request.Username.Trim().ToLower();

            // ad login
            var ad_authentication = _adService.AuthenticateUser(username, request.Password);
            if (!ad_authentication.IsValid)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "Password is not matched."
                };
            }

            // Fetch user from database
            var user = await _userRepository.GetUserByUsernameAsync(username);

            if (user == null)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "User is not authorized to access the system"
                };
            }

            if (!user.IsActive)
            {
                return new LoginResponse
                {
                    Status = false,
                    Message = "User is not active"
                };
            }

            // Generate JWT Token
            var token = _jwtService.GenerateToken(user.Username, ad_authentication.UserName, user.UserRole);

            return new LoginResponse
            {
                Status = true,
                Message = "login success",
                UserData = user,
                Token = token
            };
        }

    }
}
