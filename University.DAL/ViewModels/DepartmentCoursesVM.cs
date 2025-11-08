using University.DAL.Entities;

namespace University.Models.ViewModels
{
    public class DepartmentCoursesVM
    {
        public Department Department { get; set; }
        public List<Course>  CoursesExistsInDepartment { get; set; }
        public List<Course>  CoursesDoesnotExistsInDepartment { get; set; }
    }
}
