using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SLYMOVIE.APPLICATION.UserService;
using SLYMOVIE.CORE.DTOs.User;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SLYMOVIE.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _user;
        private readonly IConfiguration _configuration;
        public AccountController(IUserService user, IConfiguration configuration)
        {
            _user = user;
            _configuration = configuration;
        }

        /// <summary>
        /// test
        /// </summary>
        /// <param name="dTO"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDTO dTO)
        {
            var res = await _user.RegisterAsync(dTO);
               return res.IsSuccess ? Ok(res) : BadRequest(res);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDTO dTO)
        {
            var res = await _user.LoginAsync(dTO);
               return res.IsSuccess ? Ok(res) : BadRequest(res);
        }
        [HttpGet("generate-token")]
        [AllowAnonymous]
        public IActionResult GenerateTestToken()
        {
            var jwt = _configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwt["Key"]!);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "TestUser"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { Token = tokenString });
        }
    }
}
