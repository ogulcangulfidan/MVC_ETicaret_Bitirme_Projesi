using Entites.Models;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public sealed class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContext context) : base(context)
        {

        }

        public void AddCategory(Category category) => Add(category);

        public void DeleteCategory(Category category)=>Delete(category);

        public IQueryable<Category> GetAllCategories(bool trackChanges)
        {
            return FindAll(trackChanges);
        }

        

        public Category? GetOneCategory(int id, bool trackChanges)
        {
            return FindById(x=>x.CategoryId.Equals(id), trackChanges);
        }

        public void UpdateCategory(Category category) => Update(category);
    }
}
