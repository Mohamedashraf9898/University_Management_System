namespace University.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public int Capacity { get; set; }
        public bool Status { get; set; } = true;
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        public override string ToString()
        {
            return $"{Id}  ::: {DeptName}";
        }
    }
}
