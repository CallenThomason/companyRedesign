using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Repository;

namespace api.Services
{
    public class PersonalServices : IPersonalServices
    {
        private readonly IPersonalRepository _repository;
        public PersonalServices(IPersonalRepository repository)
        {
            _repository = repository;
        }

        //Get All
        public async Task<List<ResponsePersonalDTO>> GetAllAsync()
        {
            List<Personal> personals = await _repository.GetAllAsync();
            return personals.Select(ToDto).ToList();
        }

        //Get By Id
        public async Task<ResponsePersonalDTO?> GetByIdAsync(int id)
        {
            Personal? personal = await _repository.GetByIdAsync(id);

            if (personal is null)
            {
                return null;
            }

            return ToDto(personal);
        }

        //Create
        public async Task<ResponsePersonalDTO> CreateAsync(CreatePersonalDTO dto)
        {
            Personal personal = new Personal();
            personal.Header = dto.Header;
            personal.Header2 = dto.Header2;
            personal.Header2_tag = dto.Header2_tag;
            personal.Header3 = dto.Header3;
            personal.Header3_tag = dto.Header3_tag;
            personal.Name = dto.Name;
            personal.Button_txt = dto.Button_txt;


            _repository.CreatePersonalAsync(personal);

            Personal saved = await _repository.CreatePersonalAsync(personal);
            return ToDto(personal);
        }

        //Helper
        private static ResponsePersonalDTO ToDto(Personal personal)
        {
            return new ResponsePersonalDTO
            {
                Id = personal.Id,
                Header = personal.Header,
                Header2 = personal.Header2,
                Header2_tag = personal.Header2_tag,
                Header3 = personal.Header3,
                Header3_tag = personal.Header3_tag,
                Name = personal.Name,
                Button_txt = personal.Button_txt,
            };
        }
    }
}