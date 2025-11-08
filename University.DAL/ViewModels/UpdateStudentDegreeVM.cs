
using University.DAL.Entities;

namespace University.Models.ViewModels
{
    public class StudentDegreeVM
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int? Grade { get; set; }
    }
    public class UpdateStudentDegreeVM
    {
        public Department Department { get; set; }
        public Course? Course { get; set; }
        public List<StudentDegreeVM> StudentsDegrees { get; set; }

        //public Dictionary<int, int>? StudentDegrees { get; set; }
    }
}
