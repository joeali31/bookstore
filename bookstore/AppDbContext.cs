using bookstore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookstore
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database= Bookstore ; Trusted_Connection=True ; TrustServerCertificate=True");
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Authors> Authors { get; set; }

    }
}
