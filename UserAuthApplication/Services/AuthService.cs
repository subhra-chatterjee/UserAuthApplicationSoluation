using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ObjectPool;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using UserAuthApplication.Data;
using UserAuthApplication.Entity;
using UserAuthApplication.Model;

namespace UserAuthApplication.Services
{
    public class AuthService : IAuthService
    {
        private readonly MyDBContext _context;
        private readonly IConfiguration Configuration;

        public AuthService(IConfiguration configuration, MyDBContext dBContext)
        {
            this.Configuration = configuration;
            this._context = dBContext;
        }

        public async Task<User?> RegisterAsync(UserDTO userReq)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == userReq.USerName))
                return null;
            User _user = new User();
            _user.UserName = userReq.USerName;
            _user.PasswordHash = new PasswordHasher<User>().HashPassword(_user, userReq.Password);
            _user.Roles = userReq.Roles;
            await _context.Users.AddAsync(_user);
            await _context.SaveChangesAsync();
            return _user;
        }


        public async Task<TokenResponseDTO?> LogIn(UserDTO userReq)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userReq.USerName);
            if (user is null)
                return null;
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, userReq.Password) == PasswordVerificationResult.Failed)
                return null;
            var token = new TokenResponseDTO()
            {
                RefreshToken = await GenarateRefreshToken(user),
                AccessToken = CreateToken(user)
            };
            return token;
        }

        private async Task<string?> GenarateRefreshToken(User user)
        {
            var randamNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randamNumber);
            var refreshToken = Convert.ToBase64String(randamNumber);
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(1);
            await _context.SaveChangesAsync();
            return refreshToken;
        }
        private string CreateToken(User user)
        {
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Roles)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetValue<string>("AppSetting:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescripter = new JwtSecurityToken(
                issuer: Configuration.GetValue<string>("AppSetting:Issuer"),
                audience: Configuration.GetValue<string>("AppSetting:Audience"),
                claims: Claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescripter);
        }

        public async Task<TokenResponseDTO?> RefreshToken(TokenRequestDTO tokenRequest)
        {
            var user = await _context.Users.FindAsync(tokenRequest.UserId);
            if (user is null || user.RefreshToken != tokenRequest.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
                return null;
            var token = new TokenResponseDTO()
            {
                AccessToken = CreateToken(user),
                RefreshToken = await GenarateRefreshToken(user)
            };
            return token;
        }
    }
}
