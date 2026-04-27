using AutoMapper;
using Entites.DTO;
using Entites.Models;
using Entites.RequsetParameters;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public ProductService(IRepositoryManager repositoryManager,IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }
        public void Add(ProductDtoForInsertion productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            _repositoryManager.Products.AddProduct(product);
            _repositoryManager.Save();
        }

        public void Delete(int id)
        {
            var model = GetOneProduct(id, true);
            if(model is not null)
            {
                _repositoryManager.Products.DeleteProduct(model);
                _repositoryManager.Save();
            }
            
        }

        public IEnumerable<Product> GetAllProduct(bool trackChanges)
        {
          return _repositoryManager.Products.GetAllProduct(trackChanges).ToList();
        }

        public IEnumerable<Product> GetAllProductWithDetails(ProductRequestParameters parameters)
        {
            return  _repositoryManager.Products.GetAllProductWithDetails(parameters).ToList();
        }

        public Product? GetOneProduct(int id, bool trackChanges)
        {
            var product= _repositoryManager.Products.GetOneProduct(id, trackChanges);
            if (product is null)
            {
                throw new NullReferenceException("Product Boş");
            }
            return product;
        }

        public ProductDtoForUpdate? GetoneProductDto(int id, bool trackChanges)
        {
            var product = _repositoryManager.Products.GetOneProduct(id, trackChanges);
            var mapper = _mapper.Map<ProductDtoForUpdate>(product);
            return mapper;
        }

        public int GetProdcutWithCategory(int categoryId)
        {
            return _repositoryManager.Products.GetProdcutWithCategory(categoryId);
        }

        public IEnumerable<Product> GetProductForFotter()
        {
            return _repositoryManager.Products.GetProductForFotter().ToList();
        }

        public Product? GetProductWithComments(int id)
        {
            return _repositoryManager.Products.GetAllProductWitComments(id);
        }

        public IEnumerable<Product> GetShowCaseProduct(bool trackChanges)
        {
            return _repositoryManager.Products.GetShowCaseProduct(trackChanges).ToList();
        }

        public void Update(ProductDtoForUpdate productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            _repositoryManager.Products.Update(product);
            _repositoryManager.Save();
        }
    }
}
