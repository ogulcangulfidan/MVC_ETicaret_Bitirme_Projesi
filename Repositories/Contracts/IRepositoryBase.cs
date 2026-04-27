using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface IRepositoryBase<T>
    {
        IQueryable<T> FindAll(bool trackchanges);
        void Add(T entity);
        void Delete(T entity);
        void Update(T Entity);
        T? FindById(Expression<Func<T,bool>> predicate,bool trackChanges);
    }
}
