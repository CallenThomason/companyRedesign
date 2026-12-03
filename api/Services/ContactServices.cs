using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Models;
using api.Repository;

namespace api.Services
{
    public class ContactServices : IContactServices
    {
        private readonly IContactRepository _repository;
        public ContactServices(IContactRepository repository)
        {
            _repository = repository;
        }

        //GetAll
        public async Task<List<ResponseContactDTO>> GetAllAsync()
        {
            List<Contact> contacts = await _repository.GetAllAsync();
            return contacts.Select(ToDto).ToList();
        }

        //GetById
        public async Task<ResponseContactDTO?> GetByIdAsync(int id)
        {
            Contact? contact = await _repository.GetByIdAsync(id);

            if (contact is null)
            {
                return null;
            }

            return ToDto(contact);
        }

        //Add 
        public async Task<ResponseContactDTO> CreateAsync(CreateContactDTO dto)
        {
            Contact contact = new Contact();
            contact.Header = dto.Header;
            contact.Tagline1 = dto.Tagline1;
            contact.Tagline2 = dto.Tagline2;
            contact.Social = dto.Social;
            contact.Location = dto.Location;
            contact.Loc_Tagline = dto.Loc_Tagline;
            contact.Call = dto.Call;
            contact.Phone = dto.Phone;

           // _repository.CreateContactAsync(contact);

            Contact saved = await _repository.CreateContactAsync(contact);
            return ToDto(saved);
        }

        //Helper
        private static ResponseContactDTO ToDto(Contact contact)
        {
            return new ResponseContactDTO
            {
                Id = contact.Id,
                Header = contact.Header,
                Tagline1 = contact.Tagline1,
                Tagline2 = contact.Tagline2,
                Social = contact.Social,
                Location = contact.Location,
                Loc_Tagline = contact.Loc_Tagline,
                Call = contact.Call,
                Phone = contact.Phone
            };
        }
    }
}