using University.BLL.Interfaces;
using University.DAL.Data;
using University.DAL.Entities;

namespace University.Repository
{
    public class StudentCourseRepository : IStudentCourseRepository
    {
        UniversityDbContext dbContext;
        public StudentCourseRepository(UniversityDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void AddStudentGrade(int courseId, int studentId, int grade)
        {
            var existingRecord = dbContext.StudentCourses
        .FirstOrDefault(sc => sc.CourseId == courseId && sc.StudentId == studentId);

            if (existingRecord != null)
            {
                existingRecord.Grade = grade;
                dbContext.StudentCourses.Update(existingRecord);
            }
            else
            {
                dbContext.StudentCourses.Add(new StudentCourse
                {
                    CourseId = courseId,
                    StudentId = studentId,
                    Grade = grade
                });
            }
        }

        public void Save()
        {
            dbContext.SaveChanges();
        }
    }
}
