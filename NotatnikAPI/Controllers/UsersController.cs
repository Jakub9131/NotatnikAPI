using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotatnikAPI.DTOs;
using NotatnikAPI.Services;
using System.Threading.Tasks;

namespace NotatnikAPI.Controllers
{
    
    [Route("")] 
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = await _userService.Register(dto.Email, dto.Password);

            if (user == null)
            {
                return BadRequest("Użytkownik o podanym adresie email już istnieje.");
            }

            return Ok();
        }

        
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(TokenDto), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _userService.Authenticate(dto.Email, dto.Password);

            if (token == null)
            {
                return Unauthorized();
            }

            return Ok(new TokenDto { Token = token });
        }
    }
}