using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserAuthApplication.Entity;
using UserAuthApplication.Model;
using UserAuthApplication.Services;

namespace UserAuthApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User?>> Register(UserDTO userReq)
        {
            var user=await authService.RegisterAsync(userReq);
            if(user is null)
                return BadRequest("User already exists");
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string?>> LogIn(UserDTO userReq)
        {
            var token=await authService.LogIn(userReq);
            if (token is null)
                return BadRequest("UserName/Password is Wrong");
            
            return Ok(token);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDTO?>> RefreshToken(TokenRequestDTO tokenRequest)
        {
            var token = await authService.RefreshToken(tokenRequest);
            if (token is null)
                return BadRequest("Invalid client request");
            return Ok(token);
        }

        [Authorize]
        [HttpGet("test")]
        public ActionResult<string> Test()
        {
            return Ok("API is working");
        }

        [HttpGet("getadmin")]
        [Authorize(Roles = "Admin")]
        public ActionResult<string> GetAdmin()
        {
            return Ok("I am Admin");
        }

    }
}
