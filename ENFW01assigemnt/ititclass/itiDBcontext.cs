using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENFW01assigemnt.ititclass
{
    public class itiDBcontext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-19JP13B\\SQLEXPRESS;Database=itiDB;Trusted_Connection=true;TrustServerCertificate=true;");
        }
       DbSet<Student> Students { get; set; }
       DbSet<Instructor> Instructors { get; set; }
       DbSet<Department> Departments { get; set; }
         DbSet<Course> Courses { get; set; }
         DbSet<Course_Inst> Course_Insts { get; set; }
         DbSet<Topic> topic { get; set; }

    }
}
