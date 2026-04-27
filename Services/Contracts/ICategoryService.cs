using Entites.DTO;
using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAllCategories(bool trackChanges);
        Category? GetOneCategory(int id,bool trackChanges);
        void Add(Category category);
        void AddCategoryDto(CategoryDtoForInsertion categoryDto);
        void Update(Category category);
        void Delete(int id);

    }
}
