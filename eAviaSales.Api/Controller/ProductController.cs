using AutoMapper;
using eAviaSales.Api.Filters;
using eAviaSales.BusinessLayer;
using eAviaSales.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace eAviaSales.Api.Controller
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public ProductController(IMapper mapper, IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
        }

        private BusinessLogic GetBL() => new(_config["Jwt:Key"]!, _config["Jwt:Issuer"]!, _config["Jwt:Audience"]!, _mapper);

        [HttpGet]
        public IActionResult GetAll() => Ok(GetBL().GetProductAction().GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = GetBL().GetProductAction().GetById(id);
            return product == null ? NotFound() : Ok(product);
        }

        [HttpPost]
        [AdminMod]
        public IActionResult Create([FromBody] ProductDto dto) => StatusCode(201, GetBL().GetProductAction().Create(dto));

        [HttpPut("{id}")]
        [AdminMod]
        public IActionResult Update(int id, [FromBody] ProductDto dto)
        {
            var result = GetBL().GetProductAction().Update(id, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        [AdminMod]
        public IActionResult Delete(int id) => GetBL().GetProductAction().Delete(id) ? NoContent() : NotFound();
    }
}