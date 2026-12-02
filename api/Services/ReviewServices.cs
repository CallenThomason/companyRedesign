using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Repository;

namespace api.Services
{
    public class ReviewServices : IReviewServices 
    {
         private readonly IReviewRepository _repo;
        public ReviewServices(IReviewRepository repo)
        {
            _repo = repo; 
        }
        public async Task<ResponseReviewDto> CreateAsync(CreateReviewDto dto)
        {
            ReviewModel page = new ReviewModel(); 

          
           page.Name = dto.Name; 
           page.Review = dto.Review; 

          ReviewModel saved = await _repo.CreateAsync(page); 
            return ToDto(saved); 
            
        }

        public async Task<List<ResponseReviewDto>> GetAllAsync()
        {
            List<ReviewModel> page = await _repo.GetAllAsync();
            return page.Select(ToDto).ToList(); 

        }

        public async Task<ResponseReviewDto?> GetByIdAsync(int id)
        {
            ReviewModel? page = await _repo.GetByIdAsync(id);
            if(page is null)
            {
                return null; 
            }
            return ToDto(page); 
        }
          private static ResponseReviewDto ToDto(ReviewModel review)
        {
           ResponseReviewDto dto = new ResponseReviewDto(); 
            dto.Id = review.Id; 
            dto.Name = review.Name; 
            dto.Review = review.Review; 
           

            return dto; 
        }
    }
}