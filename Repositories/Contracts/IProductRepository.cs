using Entites.Models;
using Entites.RequsetParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface IProductRepository:IRepositoryBase<Product>
    {
        IQueryable<Product> GetAllProduct(bool tracChanges);
        IQueryable<Product> GetShowCaseProduct(bool tracChanges);
        //Kategoriye Göre Arama yapmak için kullanılır.
        IQueryable<Product> GetAllProductWithDetails(ProductRequestParameters parameters);

        int GetProdcutWithCategory(int categoryId);
        IQueryable<Product> GetProductForFotter();
        Product? GetAllProductWitComments(int id);
        Product? GetOneProduct(int id,bool trackChanges);
        void AddProduct(Product product);
        void DeleteProduct(Product product);
        void UpdateProduct(Product product);
    }
}
