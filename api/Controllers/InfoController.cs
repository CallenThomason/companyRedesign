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
    public class InfoController : ControllerBase
    {
                 private readonly IInfoServices _services; 
        public InfoController(IInfoServices services)
        {
            _services = services; 
        }
        [HttpGet]
        public async Task<ActionResult<List<ResponseInfoDto>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());  
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseInfoDto>> GetById(int id)
        {
            ResponseInfoDto? found = await _services.GetByIdAsync(id);
            if(found is null)
            {
                return NotFound($"Info Page with the id {id} could not be found"); 
            }
            return Ok(found); 
        }
         [HttpPost("create")]
        public async Task<ActionResult<ResponseInfoDto>> Create([FromBody] CreateInfoDto dto)
        {
            ResponseInfoDto page = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = page.Id}, page); 
        }
    //        "title": "Auto Glass Is What We Do BEST!",
    // "disc": "J.B. Autoglass specializes in automotive glass replacement in passenger cars as well as farm equipment, heavy diesel trucks including fleet service.In addition to windshield replacement we can custom cut glass to fit your automotive application from classic cars to Cat loaders and everything in between. J.B. Autoglass welcomes glass claims through your insurance and in most cases can repair chips in your windshield at no cost to you(through your insurance) If you are looking for an experienced, pain free glass experience J.B. Autoglass is the place!",
    // "choice":  "JB offers only the best in experienced technicians, quality materials, reliable services, and pricing. JB auto will do whatever it takes to make sure its customers leave feeling satisfied and happy! ",
    // "stepOne": "Contact Us", 
    // "stepTwo": "Get Your Quote",
    // "stepThree": "Schedule Service", 
    // "stepFour": "Get Back on the Road",
    // "subTextOne": "Call or submit a request for a free quote.",
    // "subTextTwo": "Discuss your vehicle and auto glass needs.",
    // "subTextThree": "Arrange a convenient time for your service.",
    // "subTextFour": "Have your auto glass serviced by the team"
    }
}