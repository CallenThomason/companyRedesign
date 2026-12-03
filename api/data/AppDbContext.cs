using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Contact> Contacts {get; set;}

        public DbSet<Personal> Personals {get; set;}
        public DbSet<ReviewModel> Reviews {get; set;}
      
         public DbSet<MainModel> MainPage {get; set;} 
         public DbSet<InfoModel> Info {get; set;}
    }
}