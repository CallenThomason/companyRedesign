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
    public class ContactController : ControllerBase
    {
      private readonly IContactServices _services;

        public ContactController(IContactServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponseContactDTO>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());
        }

        [HttpGet("GetById/{Id}")]
        public async Task<ActionResult<ResponseContactDTO>> GetById(int Id)
        {
            ResponseContactDTO? contact = await _services.GetByIdAsync(Id);

            if (contact is null)
            {
                return NotFound();
            }

            return Ok(contact);
        }

        [HttpPost("AddContact")]
        public async Task<ActionResult<ResponseContactDTO>> AddContact([FromBody] CreateContactDTO dto)
        {
            ResponseContactDTO contact = await _services.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
        }
    }
}