using University.DAL.Entities;

namespace University.Models.ViewModels
{
    public class StudentDetailsVM
    {
        public List<Student> DeptStudents { get; set; }
        public Department Department { get; set; }
    }
}
