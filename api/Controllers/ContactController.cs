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
    //      "header": "GET IN TOUCH",
    // "tagline1": "Have Questions Or Need A Quote?",
    // "tagline2":  "Send a Message and We'd be Happy To Help!",
    // "social": "Proffessional Care with Quality You Can Trust", 
    // "location": "Repair Minor Chips and Cracks Before They Spread",
    // "loc_Tagline": "Ready To Get Back On The Road", 
    // "call": "Let An Experienced Technician Take Care of Your Auto Glass Needs",
    // "phone": "Free Quote Today"
     }
}