using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MainController : ControllerBase
    {
        private readonly IMainServices _services; 
        public MainController(IMainServices services)
        {
            _services = services; 
        }
        [HttpGet]
        public async Task<ActionResult<List<MainDto>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());  
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<MainDto>> GetById(int id)
        {
            MainDto? found = await _services.GetByIdAsync(id);
            if(found is null)
            {
                return NotFound($"Category with the id {id} could not be found"); 
            }
            return Ok(found); 
        }
        public async Task<ActionResult<MainDto>> Create([FromBody] MainCreateDto dto)
        {
            MainDto page = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = page.Id}, page); 
        }
    }
}