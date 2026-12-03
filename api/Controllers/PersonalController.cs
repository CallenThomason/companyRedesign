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

    //      "header": "About Us",
    // "header2": "Our Mission",
    // "header2_tag":  "JB AutoGlass aims to bring the most affordable and highest quality AutoGlass to the central valley. Even when times are tough we aim to keep our prices fair and affordable, while giving customers the experience that they deserve.  ",
    // "header3": "Meet The Founder", 
    // "header3_tag": "Where do you think the JB in JB AutoGlass comes from? Jeremy Blancarte of course! He started JB autoGlass in 2006, and has been working in the auto glass industry for well over 20 years. He is an active member in his community, spending his weekends attending Trap Shoots and helping out at his local VFW. ",
    // "name": "Jeremy Blancarte", 
    // "button_txt": "Schedule Free Quote!"


    }
}