using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.Http.HttpResults;


namespace api.Services
{
    public class InfoServices : IInfoServices
    {
        private readonly IInfoRepository _repo;
        public InfoServices(IInfoRepository repo)
        {
            _repo = repo;
        }
        public async Task<ResponseInfoDto> CreateAsync(CreateInfoDto dto)
        {
            InfoModel page = new InfoModel();


            page.Title = dto.Title;
            page.Disc = dto.Disc;
            page.Choice = dto.Choice;
            page.StepOne = dto.StepOne;
            page.StepTwo = dto.StepTwo;
            page.StepThree = dto.StepThree;
            page.StepFour = dto.StepFour;
            page.SubTextOne = dto.SubTextOne;
            page.SubTextTwo = dto.SubTextTwo;
            page.SubTextThree = dto.SubTextThree;
            page.SubTextFour = dto.SubTextFour;


            InfoModel saved = await _repo.CreateAsync(page);
            return ToDto(saved);

        }

        public async Task<List<ResponseInfoDto>> GetAllAsync()
        {
            List<InfoModel> page = await _repo.GetAllAsync();
            return page.Select(ToDto).ToList();

        }

        public async Task<ResponseInfoDto?> GetByIdAsync(int id)
        {
            InfoModel? page = await _repo.GetByIdAsync(id);
            if (page is null)
            {
                return null;
            }
            return ToDto(page);
        }
        private static ResponseInfoDto ToDto(InfoModel info)
        {
            ResponseInfoDto dto = new ResponseInfoDto();
            dto.Id = info.Id;
            dto.Title = info.Title;
            dto.Disc = info.Disc;
            dto.Choice = info.Choice;
            dto.StepOne = info.StepOne;
            dto.StepTwo = info.StepTwo;
            dto.StepThree = info.StepThree;
            dto.StepFour = info.StepFour;
            dto.SubTextOne = info.SubTextOne;
            dto.SubTextTwo = info.SubTextTwo;
            dto.SubTextThree = info.SubTextThree;
            dto.SubTextFour = info.SubTextFour;

            return dto;


        }
    }
}