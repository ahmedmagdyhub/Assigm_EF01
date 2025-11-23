using EFCore01.Models_iti;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigm_EF01.DbContextDatabase
{
    internal class DbContextiti : DbContext 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {



            optionsBuilder.UseSqlServer("Server=.;Database=itiDB;Trusted_Connection=True;TrustServerCertificate=true");

        }
        public DbSet<Student> Students { get; set; }

        public DbSet<Departments> Departments { get; set; }
        public DbSet<Instructor> instructors { get; set; }
        public DbSet<Courses> Courses { get; set; }

        public DbSet<Topics> Topics { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }

        public DbSet<Course_Instructor> Course_Instructors { get; set; }

    }
}
