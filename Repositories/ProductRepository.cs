using System;
using Entites.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories.Contracts;
using Microsoft.EntityFrameworkCore;
using Entites.RequsetParameters;
using Repositories.Extensions;

namespace Repositories
{
    //Bu sınıf en son sınıf olduğundan sealed yazdım kalıtım alınamaz.
    public sealed class ProductRepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(RepositoryContext context) : base(context)
        {

        }

        public void AddProduct(Product product) => Add(product);

        public void DeleteProduct(Product product) => Delete(product);

        public IQueryable<Product> GetAllProduct(bool trackChanges) => FindAll(trackChanges);

        public Product? GetAllProductWitComments(int id)
        {
            return _context.Products.Include(c => c.Comments).FirstOrDefault(p => p.ProductId.Equals(id));
        }

        public IQueryable<Product> GetAllProductWithDetails(ProductRequestParameters parameters)
        {
            //return parameters.CategoryId is null ?
            //     _context.Products.Include(p=>p.Category):
            //     _context.Products.Include(p=>p.Category).Where(p => p.CategoryId==parameters.CategoryId);

            //Bu kısmı Extension içindeki FilteredByCategory extension metodu ile çözdüm.
            return _context.Products.FilteredByCategory(parameters.CategoryId)
                .FilteredByName(parameters.SearchTerm)
                .FilteredByPrice(parameters.MinPrice, parameters.MaxPrice, parameters.isValid);
                
        }

        public Product? GetOneProduct(int id, bool trackChanges)
        {
            return FindById(x=>x.ProductId.Equals(id), trackChanges);
        }

        public int GetProdcutWithCategory(int categoryId)
        {
            return _context.Products.Where(p => p.CategoryId.Equals(categoryId)).Count();
        }

        public IQueryable<Product> GetProductForFotter()
        {
            return _context.Products.Take(3);
        }

        public IQueryable<Product> GetShowCaseProduct(bool trackChanges)
        {
            return trackChanges ? _context.Products.Where(p => p.ShowCase.Equals(true))
            : _context.Products.Where(p => p.ShowCase.Equals(true)).AsNoTracking();
        }

        public void UpdateProduct(Product product) => Update(product);
    }
}
