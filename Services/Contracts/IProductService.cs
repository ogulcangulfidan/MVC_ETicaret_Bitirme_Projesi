using Entites.DTO;
using Entites.Models;
using Entites.RequsetParameters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllProduct(bool trackChanges);
        Product? GetOneProduct(int id,bool trackChanges);
        IEnumerable<Product> GetAllProductWithDetails(ProductRequestParameters parameters);
        IEnumerable<Product> GetShowCaseProduct(bool trackChanges);
        public IEnumerable<Product> GetProductForFotter();
        ProductDtoForUpdate? GetoneProductDto(int id, bool trackChanges);
        public int GetProdcutWithCategory(int categoryId);
        Product? GetProductWithComments(int id);
        void Add(ProductDtoForInsertion productdto);
        void Update(ProductDtoForUpdate productDto);
        void Delete(int id);
    }
}
