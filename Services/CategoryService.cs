using AutoMapper;
using Entites.DTO;
using Entites.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public CategoryService(IRepositoryManager repositoryManager,IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }

        public void Add(Category category)
        {
            _repositoryManager.Categories.AddCategory(category);
            _repositoryManager.Save();
        }

        public void AddCategoryDto(CategoryDtoForInsertion categoryDto)
        {
            var category = _mapper.Map<Category>(categoryDto);
            Add(category);
        }

        public void Delete(int id)
        {
            var category = GetOneCategory(id, false);
            if (category is not null)
            {
                _repositoryManager.Categories.DeleteCategory(category);
                _repositoryManager.Save();
            }
            
        }

        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return _repositoryManager.Categories.GetAllCategories(trackChanges).ToList();
        }

        public Category? GetOneCategory(int id, bool trackChanges)
        {
          return  _repositoryManager.Categories.GetOneCategory(id, trackChanges);
        }

        public void Update(Category category)
        {
            _repositoryManager.Categories.UpdateCategory(category);
            _repositoryManager.Save();
        }
    }
}
