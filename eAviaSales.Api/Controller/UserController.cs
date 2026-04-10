using AutoMapper;
using eAviaSales.Api.Filters;
using eAviaSales.BusinessLayer;
using eAviaSales.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace eAviaSales.Api.Controller
{
    [Route("api/users")]
    [ApiController]
    [UserMod]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public UserController(IMapper mapper, IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
        }

        private BusinessLogic GetBL() => new(_config["Jwt:Key"]!, _config["Jwt:Issuer"]!, _config["Jwt:Audience"]!, _mapper);

        [HttpGet]
        [AdminMod]
        public IActionResult GetAll() => Ok(GetBL().GetUserAction().GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = GetBL().GetUserAction().GetById(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserRegisterDto dto)
        {
            var result = GetBL().GetUserAction().Update(id, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("change-password")]
        public IActionResult ChangePassword([FromBody] ChangePasswordDto dto)
        {
            GetBL().GetUserAction().ChangePassword(User, dto);
            return Ok(new { message = "Password changed" });
        }

        [HttpDelete("{id}")]
        [AdminMod]
        public IActionResult Delete(int id) => GetBL().GetUserAction().Delete(id) ? NoContent() : NotFound();
    }
}