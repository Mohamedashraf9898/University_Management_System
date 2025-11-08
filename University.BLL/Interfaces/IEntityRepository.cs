using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.BLL.Interfaces
{
    public interface IEntityRepository<T>
    {

        IEnumerable<T> GetAll();
        T GetById(int id);
        T Insert(T student);
        T Update(T student);
        void Delete(int id);
        int Save();
    }
}
