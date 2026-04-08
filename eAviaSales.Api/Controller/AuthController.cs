using AutoMapper;
using eAviaSales.BusinessLayer;
using eAviaSales.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace eAviaSales.Api.Controller
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public AuthController(IMapper mapper, IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
        }

        private BusinessLogic GetBL() => new(
            _config["Jwt:Key"]!,
            _config["Jwt:Issuer"]!,
            _config["Jwt:Audience"]!,
            _mapper); // Передаем маппер

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = GetBL().GetUserLoginAction().Login(dto);
            return Ok(new { token = result.Token, role = result.Role.ToLower(), userId = result.UserId, username = result.Username });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            GetBL().GetUserRegAction().Register(dto);
            return StatusCode(201, new { message = "Registered successfully" });
        }
    }
}