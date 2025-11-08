using Microsoft.EntityFrameworkCore;
using University.BLL.Interfaces;
using University.DAL.Data;
using University.DAL.Entities;

namespace University.Repository
{
    public class StudentRepository : IEntityRepository<Student>
    {
        UniversityDbContext dbContext;

        public StudentRepository(UniversityDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public void Delete(int id)
        {
            var stud = dbContext.Students.Include(s => s.Department).SingleOrDefault(s => s.Id == id);
            dbContext.Students.Remove(stud);
        }

        public IEnumerable<Student> GetAll()
        {
            return dbContext.Students.Include(s => s.Department).ToList();

        }

        public Student GetById(int id)
        {
            return dbContext.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
        }

        public Student Insert(Student student)
        {
            dbContext.Students.Add(student);
            return student;
        }



        public int Save()
        {
            return dbContext.SaveChanges();
        }

        public Student Update(Student student)
        {
            dbContext.Students.Update(student);
            return student;
        }
    }
}
