using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Repository
{
    public interface IInfoRepository
    {
        Task<List<InfoModel>> GetAllAsync(); 
         Task<InfoModel?> GetByIdAsync(int id); 
         Task<InfoModel> CreateAsync(InfoModel page); 
    }
}