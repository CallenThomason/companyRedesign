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
        [HttpPost("create")]
        public async Task<ActionResult<MainDto>> Create([FromBody] MainCreateDto dto)
        {
            MainDto page = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = page.Id}, page); 
        }
//         {
//     "header": "Quality Auto Glass Without The High Price",
//     "supportTitleOne": "Wind Shield Replacement",
//     "supportTitleTwo":  "Wind Shield Repair",
//     "supportTextOne": "Proffessional Care with Quality You Can Trust", 
//     "supportTextTwo": "Repair Minor Chips and Cracks Before They Spread",
//     "callHeader": "Ready To Get Back On The Road", 
//     "callText": "Let An Experienced Technician Take Care of Your Auto Glass Needs",
//     "buttonText": "Free Quote Today"
// }
    }
}