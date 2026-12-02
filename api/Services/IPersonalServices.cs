using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services
{
    public interface IPersonalServices
    {
        Task<List<ResponsePersonalDTO>> GetAllAsync();
        Task<ResponsePersonalDTO?> GetByIdAsync(int id);
        Task<ResponsePersonalDTO> CreateAsync(CreatePersonalDTO dto);
    }
}