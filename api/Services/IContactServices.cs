using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;

namespace api.Services
{
    public interface IContactServices
    {
        Task<List<ResponseContactDTO>> GetAllAsync();
        Task<ResponseContactDTO?> GetByIdAsync(int id);
        Task<ResponseContactDTO> CreateAsync(CreateContactDTO dto);
    }
}