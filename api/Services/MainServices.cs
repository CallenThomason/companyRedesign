using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Repository;

namespace api.Services
{
    public class MainServices : IMainServices
    {
        private readonly IMainRepository _repo;
        public MainServices(IMainRepository repo)
        {
            _repo = repo; 
        }
        public async Task<MainDto> CreateAsync(MainCreateDto dto)
        {
            MainModel page = new MainModel(); 

          
            page.Header = dto.Header; 
          
            page.SupportTextOne = dto.SupportTextOne; 
            page.SupportTextTwo = dto.SupportTextTwo;
            page.SupportTitleOne = dto.SupportTitleOne;
            page.SupportTitleTwo = dto.SupportTitleTwo; 
            page.CallHeader = dto.CallHeader; 
            page.CallText = dto.CallText; 
            page.ButtonText = dto.ButtonText; 

            MainModel saved = await _repo.CreateAsync(page); 
            return ToDto(saved); 
            
        }

        public async Task<List<MainDto>> GetAllAsync()
        {
            List<MainModel> page = await _repo.GetAllAsync();
            return page.Select(ToDto).ToList(); 

        }

        public async Task<MainDto?> GetByIdAsync(int id)
        {
            MainModel? page = await _repo.GetByIdAsync(id);
            if(page is null)
            {
                return null; 
            }
            return ToDto(page); 
        }
          private static MainDto ToDto(MainModel main)
        {
           MainDto dto = new MainDto(); 
            dto.Id = main.Id; 
            dto.Header = main.Header; 
           
            dto.SupportTextOne = main.SupportTextOne; 
            dto.SupportTextTwo = main.SupportTextTwo;
            dto.SupportTitleOne = main.SupportTitleOne;
            dto.SupportTitleTwo = main.SupportTitleTwo; 
            dto.CallHeader = main.CallHeader; 
            dto.CallText = main.CallText; 
            dto.ButtonText = main.ButtonText; 

            return dto; 
        }
    }
}