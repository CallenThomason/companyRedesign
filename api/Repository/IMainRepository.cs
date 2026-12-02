using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Repository
{
    public interface IMainRepository
    {
         Task<List<MainModel>> GetAllAsync(); 
         Task<MainModel?> GetByIdAsync(int id); 
         Task<MainModel> CreateAsync(MainModel page); 
    }
}