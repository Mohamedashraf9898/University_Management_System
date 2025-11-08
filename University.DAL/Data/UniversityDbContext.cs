 using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using University.DAL.Entities;

namespace University.DAL.Data
{
    public class UniversityDbContext : IdentityDbContext <ApplicationUser>
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var adminId = Guid.NewGuid().ToString();
            var studentId = Guid.NewGuid().ToString();
            var instructorId = Guid.NewGuid().ToString();
            var reoles = new List<IdentityRole>
            {

                new IdentityRole{Id = adminId,Name = "Admin", NormalizedName = "ADMIN"},
                new IdentityRole{Id = studentId,Name = "Student", NormalizedName = "STUDENT"},
                new IdentityRole{Id = instructorId,Name = "Instructor",NormalizedName = "INSTRUCTOR" }
            };
            var userId = Guid.NewGuid().ToString();
            var user = new ApplicationUser
            {
                Id = userId,
                UserName = "admin@university.gov",
                NormalizedUserName = "admin@university.gov".ToUpper(),
                Email = "admin@university.gov",
                NormalizedEmail = "admin@university.gov".ToUpper(),
                Fname = "Tia",
                Lname = "Mohamed"
            };
            user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, "Mohamed@123");
            modelBuilder.Entity<IdentityRole>().HasData(reoles);
            modelBuilder.Entity<ApplicationUser>().HasData(user);

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = adminId,
                    UserId = userId
                }
            );

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
           
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        
    }
}
