
using Microsoft.EntityFrameworkCore;
using University.BLL.Interfaces;
using University.DAL.Data;
using University.DAL.Entities;

namespace University.Repository
{
    public class DepartmentRepository : IEntityRepository<Department>, IDepartmentRepository
    {
        UniversityDbContext dbContext;
        public DepartmentRepository(UniversityDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public void Delete(int id)
        {
            var dept = dbContext.Departments.Include(d => d.Students).SingleOrDefault(d => d.Id == id);
            if (dept.Students.Count == 0)
            {
                dbContext.Departments.Remove(dept);
            }
            else
            {
                dept.Status = false;
                Update(dept);
            }


            dbContext.Departments.Remove(dept);
        }

        public IEnumerable<Department> GetAll()
        {
            return dbContext.Departments.Where(d => d.Status == true).ToList();
        }

        public Department GetById(int id)
        {
            return dbContext.Departments.Include(d => d.Students).SingleOrDefault(d => d.Id == id);
        }

        public Department? GetDepartmentWithStudents(int deptId)
        {
            return dbContext.Departments.Include(d => d.Students).FirstOrDefault(d => d.Id == deptId);
        }

        public Department Insert(Department department)
        {
            dbContext.Departments.Add(department);
            return department;
        }

        public int Save()
        {
            return dbContext.SaveChanges();
        }

        public Department Update(Department department)
        {
            dbContext.Departments.Update(department);
            return department;
        }
    }
}
