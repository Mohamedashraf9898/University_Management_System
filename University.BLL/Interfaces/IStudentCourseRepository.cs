using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.BLL.Interfaces
{
    public interface IStudentCourseRepository
    {
        void AddStudentGrade(int courseId, int studentId, int grade);
        void Save();
    }
}
