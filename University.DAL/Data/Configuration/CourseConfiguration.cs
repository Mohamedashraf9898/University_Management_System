using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using University.DAL.Entities;

namespace DemoMVC.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {

            builder.Property(c => c.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(c => c.Duration)
                   .IsRequired()
                   .HasColumnName("CrsHours");

            builder.HasMany(c => c.Departments)
                    .WithMany(d => d.Courses);
            builder.HasData(
                     new Course { Id = 1, Name = "ASP.NET Core MVC", Duration = 120 },
                     new Course { Id = 2, Name = "Entity Framework Core", Duration = 80 },
                     new Course { Id = 3, Name = "C# Advanced Topics", Duration = 90 }
                     );
        }
    }
}
