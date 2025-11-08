namespace University.Models.ViewModels
{
    public class DepartmentCourseUpdateVM
    {
        public int id { get; set; }
        public int[] coursestoRemove { get; set; }
        public int[] coursestoadd { get; set; }
    }
}
