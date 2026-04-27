using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class, new()
    {
        protected RepositoryContext _context;
        public RepositoryBase(RepositoryContext context)
        {
            _context = context;
        }
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public IQueryable<T> FindAll(bool trackchanges)
        {
            return trackchanges ? _context.Set<T>():_context.Set<T>().AsNoTracking();
        }

        public T? FindById(Expression<Func<T, bool>> predicate, bool trackChanges)
        {
            return trackChanges ? _context.Set<T>().Where(predicate).SingleOrDefault() :
                _context.Set<T>().Where(predicate).AsNoTracking().SingleOrDefault();   
        }

        public void Update(T Entity)
        {
            _context.Set<T>().Update(Entity);
        }
    }
}
