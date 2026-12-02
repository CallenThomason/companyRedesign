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
    public class PersonalController : ControllerBase 
    {
        private readonly IPersonalServices _services;
        public PersonalController(IPersonalServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponsePersonalDTO>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{Id}")]
        public async Task<ActionResult<ResponsePersonalDTO>> GetById(int Id)
        {
            ResponsePersonalDTO? personal = await _services.GetByIdAsync(Id);

            if (personal is null)
            {
                return NotFound();
            }

            return Ok(personal);
        }

        [HttpPost("AddContact")]
        public async Task<ActionResult<ResponsePersonalDTO>> AddContact([FromBody] CreatePersonalDTO dto)
        {
            ResponsePersonalDTO personal = await _services.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = personal.Id }, personal);
        }


    }
}