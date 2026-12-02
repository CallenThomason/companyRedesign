using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Repository
{
    public interface IReviewRepository
    {
         Task<List<ReviewModel>> GetAllAsync(); 
         Task<ReviewModel?> GetByIdAsync(int id); 
         Task<ReviewModel> CreateAsync(ReviewModel page); 
    }
}