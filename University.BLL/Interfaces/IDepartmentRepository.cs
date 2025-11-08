using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.DAL.Entities;

namespace University.BLL.Interfaces
{
    public interface IDepartmentRepository 
    {
        IEnumerable<Department> GetAll();
        Department GetById(int id);
        Department Insert(Department student);
        Department Update(Department student);
        Department? GetDepartmentWithStudents(int deptId);
        void Delete(int id);
        int Save();
    }
}
