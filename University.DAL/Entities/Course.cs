

namespace University.DAL.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Duration { get; set; }
        public ICollection<Department> Departments { get; set; } = new HashSet<Department>();
        public ICollection<StudentCourse> CoursesStudent { get; set; } = new HashSet<StudentCourse>();
    }
}
