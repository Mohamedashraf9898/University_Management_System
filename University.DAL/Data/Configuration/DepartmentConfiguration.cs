using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using University.DAL.Entities;

namespace DemoMVC.Configuration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.Id)
                   .HasName("DepartmentID");

            builder.Property(d => d.DeptName)
                   .IsRequired()
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(d => d.Capacity)
                   .IsRequired();

            builder.HasMany(s => s.Students)
                   .WithOne();

            builder.HasData(
                new Department { Id = 1, DeptName = "CS", Capacity = 30 },
                new Department { Id = 2, DeptName = "IS", Capacity = 25 },
                new Department { Id = 3, DeptName = "IT", Capacity = 40 }
                );
        }
    }
}
