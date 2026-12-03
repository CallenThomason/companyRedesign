
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class InfoRepository : IInfoRepository
    {
         private readonly AppDbContext _db;
       public InfoRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<InfoModel> CreateAsync(InfoModel page)
        {
           _db.Info.Add(page); 
           await _db.SaveChangesAsync(); 
           return page; 
        }

        public async Task<List<InfoModel>> GetAllAsync()
        {
            return await _db.Info.ToListAsync(); 
        }

        public async Task<InfoModel?> GetByIdAsync(int id)
        {
            return await _db.Info.FindAsync(id); 
        }
    }
}