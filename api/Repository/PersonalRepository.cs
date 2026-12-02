using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class PersonalRepository : IPersonalRepository
    {
        private readonly AppDbContext _db;
        public PersonalRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Personal>> GetAllAsync()
        {
            return await _db.Personals.ToListAsync();
        }

        public async Task<Personal?> GetByIdAsync(int id)
        {
            return await _db.Personals.FindAsync(id);
        }

        public async Task<Personal> CreatePersonalAsync(Personal personal)
        {
            _db.Personals.Add(personal);
            await _db.SaveChangesAsync();
            return personal;
        }
    }
}