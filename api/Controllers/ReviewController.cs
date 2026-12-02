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
        public async Task<ActionResult<ResponseReviewDto>> Create([FromBody] CreateReviewDto dto)
        {
            ResponseReviewDto page = await _services.CreateAsync(dto); 
            return CreatedAtAction(nameof(GetById), new {id = page.Id}, page); 
        }
    }
}