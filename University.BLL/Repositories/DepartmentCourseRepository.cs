using Microsoft.EntityFrameworkCore;
using University.DAL.Data;
using University.DAL.Entities;
using University.Models.ViewModels;

namespace University.PL.Models.Repositories
{
    public class DepartmentCourseRepository
    {

        public UniversityDbContext dbContext;
        public DepartmentCourseRepository(UniversityDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public DepartmentCoursesVM GetDepartmentCourse(int id)
        {

            bool isDepartmentExists = dbContext.Departments.Any(d => d.Id == id);
            if (!isDepartmentExists)
                return null;

            DepartmentCoursesVM model = new DepartmentCoursesVM();
            model.Department = dbContext.Departments.Include(d => d.Courses).FirstOrDefault(d => d.Id == id);

            model.CoursesExistsInDepartment = model.Department.Courses.ToList();
            var allCourses = dbContext.Courses.ToList();
            model.CoursesDoesnotExistsInDepartment = allCourses.Except(model.CoursesExistsInDepartment).ToList();
            return model;
        }

        public void UpdateDepartmentCourse(DepartmentCourseUpdateVM model)
        {
            var dept = dbContext.Departments.Include(d => d.Courses).FirstOrDefault(d => d.Id == model.id);
            if (dept == null)
                return;
            if (model.coursestoRemove != null)
            {
                var coursesToRemove = dept.Courses.Where(c => model.coursestoRemove.Contains(c.Id)).ToList();
                foreach (var course in coursesToRemove)
                {
                    dept.Courses.Remove(course);
                }
            }
            if (model.coursestoadd != null)
            {
                var coursesToAdd = dbContext.Courses.Where(c => model.coursestoadd.Contains(c.Id)).ToList();
                foreach (var course in coursesToAdd)
                {
                    dept.Courses.Add(course);
                }
            }

        }

        public Department GetDepartmentWithCourses(int id)
        {
            return dbContext.Departments.Include(d => d.Courses).FirstOrDefault(d => d.Id == id);
        }
        public void Save()
        {
            dbContext.SaveChanges();
        }

    }
}
