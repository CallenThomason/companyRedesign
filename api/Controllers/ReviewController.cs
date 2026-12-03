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
    public class ReviewController : ControllerBase
    {
         private readonly IReviewServices _services; 
        public ReviewController(IReviewServices services)
        {
            _services = services; 
        }
        [HttpGet]
        public async Task<ActionResult<List<ResponseReviewDto>>> GetAll()
        {
           return Ok(await _services.GetAllAsync());  
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseReviewDto>> GetById(int id)
        {
            ResponseReviewDto? found = await _services.GetByIdAsync(id);
            if(found is null)
            {
                return NotFound($"Review with the id {id} could not be found"); 
            }
            return Ok(found); 
        }
         [HttpPost("create")]
        public async Task<ActionResult<ResponseReviewDto>> Create([FromBody] CreateReviewDto dto)
        {
            ResponseReviewDto page = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = page.Id}, page); 
        }

        //  "name": "Hannah R.", 
    //"review": "“JB Auto Glass came by a couple of months ago to check out what looked like a chip on my front windshield. However, come to find out, it was a chip from the past that had already been filled. They were so honest and didn't charge me a dime for my stupidity! They were also so attentive and flexible when I reached out to them. I will definitely be calling them again in the future for any glass needs!”"
        
    }
}