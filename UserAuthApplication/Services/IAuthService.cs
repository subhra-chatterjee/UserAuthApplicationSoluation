using UserAuthApplication.Entity;
using UserAuthApplication.Model;

namespace UserAuthApplication.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDTO?> LogIn(UserDTO userReq);
        Task<User?> RegisterAsync(UserDTO userReq);
        Task<TokenResponseDTO?> RefreshToken(TokenRequestDTO tokenRequest);
    }
}