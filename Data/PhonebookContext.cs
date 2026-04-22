using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RazorPhonebook.Models;

namespace RazorPhonebook.Data
{
    public class PhonebookContext : DbContext
    {
        public PhonebookContext (DbContextOptions<PhonebookContext> options)
            : base(options)
        {
        }

        public DbSet<RazorPhonebook.Models.Person> People { get; set; } = default!;
        public DbSet<RazorPhonebook.Models.Phone> Phones { get; set; } = default!;
        public DbSet<RazorPhonebook.Models.Category> Categories { get; set; } = default!;
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>().ToTable("Person");
            modelBuilder.Entity<Phone>().ToTable("Phone");
            modelBuilder.Entity<Category>().ToTable("Category");
        }
    }
}
