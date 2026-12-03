using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services
{
    public interface IInfoServices
    {
        
         Task<List<ResponseInfoDto>> GetAllAsync();
        Task<ResponseInfoDto?> GetByIdAsync(int id); 
        Task<ResponseInfoDto> CreateAsync(CreateInfoDto dto);
    }
}