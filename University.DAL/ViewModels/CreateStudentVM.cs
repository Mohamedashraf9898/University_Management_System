using University.DAL.Entities;

namespace University.Models.ViewModels
{
    public class CreateStudentVM
    {
        public Student Student { get; set; }
        public List<Department>? Departments { get; set; }
    }
}
