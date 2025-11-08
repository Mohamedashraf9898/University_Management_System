using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.DAL.Entities;

namespace University.BLL.Interfaces
{
    public interface ICourseRepository
    {
        Course? GetCourseById(int courseId);
    }
}
