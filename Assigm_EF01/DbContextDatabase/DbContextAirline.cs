using Assigment_EF01.Models_Airline;
using EFCore01.Models_airlines;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF01.DbContextDatabase
{
    internal class DbContextAirline : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {



            optionsBuilder.UseSqlServer("Server=.;Database=AirLineDB;Trusted_Connection=True;TrustServerCertificate=true");

        }
        public DbSet<AirCraft> airCrafts { get; set; }
        public DbSet<Aircraf_Routs> aircraf_Routs { get; set; }
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Airline_phones> Airline_Phones { get; set; }
        public DbSet<Emp_Qulifacation> emp_Qulifacations { get; set; }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }


    }
}
