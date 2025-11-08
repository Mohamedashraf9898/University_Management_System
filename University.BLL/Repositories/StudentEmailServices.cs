

using University.DAL.Data;

namespace University.Repository
{
    public interface IStudentEmailExist
    {
        bool EmailExists(string email);
    }

    public class StudentEmailService : IStudentEmailExist
    {
        private readonly UniversityDbContext _context;

        public StudentEmailService(UniversityDbContext context)
        {
            _context = context;
        }

        public bool EmailExists(string email)
        {
            return _context.Students.Any(s => s.Email == email);
        }
    }

}
