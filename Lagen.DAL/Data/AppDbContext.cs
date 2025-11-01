using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lagen.DAL.Models;
using Lagen.Models;
using Microsoft.EntityFrameworkCore;

namespace Lagen.DAL.Data
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {



            base.OnModelCreating(modelBuilder);



            // Seeding Data

            modelBuilder.Entity<Role>().HasData(

              new Role { RoleId = 1, RoleName = "رئيس اللجنة" },
                new Role { RoleId = 2, RoleName = "نائب الرئيس" },
                new Role { RoleId = 3, RoleName = "عضو" },
                new Role { RoleId = 4, RoleName = "مقرر" }






                );


            modelBuilder.Entity<Employee>().HasData(

                new Employee { EmployeeId = 1, fullName = "أحمد محمد", jobtitle = "مهندس نظم" },
                new Employee { EmployeeId = 2, fullName = "سارة علي", jobtitle = "محلل بيانات" },
                new Employee { EmployeeId = 3, fullName = "محمد عبد الله", jobtitle = "مدير مشاريع" },
                new Employee { EmployeeId = 4, fullName = "ليلى حسن", jobtitle = "مطور برامج" }


                );


            modelBuilder.Entity<CommitteeParticipant>()
    .HasIndex(p => new { p.CommitteeId, p.EmployeeId })
    .IsUnique();

        }



        public DbSet<Committee> committees { get; set; }

        public DbSet <Employee> Employees { get; set; }

        public DbSet<Role> Roles { get; set; }


        public DbSet<CommitteeFile>CommitteeFiles { get; set; }
        public DbSet<CommitteeParticipant> committeeParticipants { get; set; }


        public DbSet<Tasks> Tasks { get; set; }

        public DbSet<TaskAssignment> TaskAssignments { get; set; }

        public DbSet<TaskComment> TaskComments { get; set; }






    }

}
