using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class MainRepository : IMainRepository
    {
       private readonly AppDbContext _db;
       public MainRepository(AppDbContext db)
        {
            _db = db; 
        }

        public async Task<MainModel> CreateAsync(MainModel page)
        {
           _db.MainPage.Add(page); 
           await _db.SaveChangesAsync(); 
           return page; 
        }

        public async Task<List<MainModel>> GetAllAsync()
        {
            return await _db.MainPage.ToListAsync(); 
        }

        public async Task<MainModel?> GetByIdAsync(int id)
        {
            return await _db.MainPage.FindAsync(id); 
        }
    }
}