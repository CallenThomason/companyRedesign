using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class ReviewRepository : IReviewRepository
    {
          private readonly AppDbContext _db;
       public ReviewRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ReviewModel> CreateAsync(ReviewModel page)
        {
           _db.Reviews.Add(page); 
           await _db.SaveChangesAsync(); 
           return page; 
        }

        public async Task<List<ReviewModel>> GetAllAsync()
        {
            return await _db.Reviews.ToListAsync(); 
        }

        public async Task<ReviewModel?> GetByIdAsync(int id)
        {
            return await _db.Reviews.FindAsync(id); 
        }
    }
}