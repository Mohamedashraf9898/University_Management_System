using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using University.DAL.Entities;

namespace DemoMVC.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id)
                   .HasName("StudentID");

            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(s => s.Age)
                   .IsRequired();
            builder.HasOne(s => s.Department)
                   .WithMany(d => d.Students)
                   .HasForeignKey(s => s.DepartmentId);

            builder.ToTable(t =>
            t.HasCheckConstraint("Stud_Age_Range", "Age BETWEEN 18 AND 30"));
            //builder.HasIndex(s=>s.Email).IsUnique()
            //       .HasDatabaseName("EmailIndex");

        }
    }
}
