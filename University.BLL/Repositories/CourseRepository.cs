using University.BLL.Interfaces;
using University.DAL.Data;
using University.DAL.Entities;

namespace DemoMVC.Repository
{
    public class CourseRepository : ICourseRepository
    {
        UniversityDbContext dbContext;
        public CourseRepository(UniversityDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public Course? GetCourseById(int courseId)
        {
            return dbContext.Courses.FirstOrDefault(c => c.Id == courseId);
        }

    }
}
