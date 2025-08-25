using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Repositories.Implementation;
using System.Linq.Expressions;
namespace Hospital.Repositories.Interfaces
{
    public interface IUnitOfWorks
    {
        IGenericRepository<T> GenericRepository<T>() where T : class;
        void Save();
    }
}
