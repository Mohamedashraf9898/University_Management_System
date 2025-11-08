namespace University.DAL.Entities
{
    public class StudentCourse
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int? Grade { get; set; } //can detect student without grade in the course
        public Student? Student { get; set; }
        public Course? Course { get; set; }

    }
}
