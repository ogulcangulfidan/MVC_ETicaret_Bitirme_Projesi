using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface ICategoryRepository:IRepositoryBase<Category>
    {
        IQueryable<Category> GetAllCategories(bool trackChanges);
        void AddCategory(Category category);
        void DeleteCategory(Category category);
        Category? GetOneCategory(int id,bool trackChanges);
        void UpdateCategory(Category category);
    }
}
