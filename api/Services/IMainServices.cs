using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services
{
    public interface IMainServices
    {
         Task<List<MainDto>> GetAllAsync();
        Task<MainDto?> GetByIdAsync(int id); 
        Task<MainDto> CreateAsync(MainCreateDto dto);
    }
}