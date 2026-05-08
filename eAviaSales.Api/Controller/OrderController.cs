using AutoMapper;
using eAviaSales.Api.Filters;
using eAviaSales.BusinessLayer;
using eAviaSales.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace eAviaSales.Api.Controller
{
    [Route("api/orders")]
    [ApiController]
    [UserMod]
    public class OrderController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public OrderController(IMapper mapper, IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
        }

        private BusinessLogic GetBL() => new(_config["Jwt:Key"]!, _config["Jwt:Issuer"]!, _config["Jwt:Audience"]!, _mapper);

        [HttpGet]
        [AdminMod]
        public IActionResult GetAll() => Ok(GetBL().GetOrderAction().GetAll());

        [HttpGet("my")]
        public IActionResult GetMyOrders() => Ok(GetBL().GetOrderAction().GetByUser(User));

        [HttpPost]
        public IActionResult Create([FromBody] OrderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return StatusCode(201, GetBL().GetOrderAction().Create(User, dto));
        }

        [HttpPut("{id}/status")]
        [AdminMod]
        public IActionResult UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var result = GetBL().GetOrderAction().UpdateStatus(id, User, dto.Status);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        [AdminMod]
        public IActionResult Delete(int id)
        {
            return GetBL().GetOrderAction().Delete(id) ? NoContent() : NotFound();
        }
    }
}