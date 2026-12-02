using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services
{
    public interface IReviewServices
    {
        
         Task<List<ResponseReviewDto>> GetAllAsync();
        Task<ResponseReviewDto?> GetByIdAsync(int id); 
        Task<ResponseReviewDto> CreateAsync(CreateReviewDto dto);
    }
}