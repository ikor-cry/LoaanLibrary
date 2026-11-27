using LoaanLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LoaanLibrary
{
    public class LoanBookContext : DbContext
    {
        public DbSet<User> users {  get; set; }
        public DbSet<Loans> Loanss { get; set; }
        public DbSet<Books> Bookss { get; set; }
        public DbSet<Reader> Readers { get; set; }

        public LoanBookContext() { }

        public LoanBookContext(DbContextOptions<LoanBookContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LoanBookDb;trusted_connection=True;TrustServerCertificate=True;");
            }
            
        }
    }
}
