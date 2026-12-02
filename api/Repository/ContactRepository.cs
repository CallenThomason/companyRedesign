using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;
namespace api.Repository 
{
    public class ContactRepository: IContactRepository
    {
        private readonly AppDbContext _db;
        public ContactRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Contact>> GetAllAsync()
        {
            return await _db.Contacts.ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _db.Contacts.FindAsync(id);
        }

        public async Task<Contact> CreateContactAsync(Contact contact)
        {
            _db.Contacts.Add(contact);
            await _db.SaveChangesAsync();
            return contact;
        }
    }
}