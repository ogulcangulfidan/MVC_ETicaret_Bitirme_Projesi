using Entites.Models;
using Entites.RequsetParameters;

namespace MVC_Store.Models
{
    public class ProductListViewModel
    {
        public IEnumerable<Product>? Products { get; set; }
        public PageInfo? PageInfo { get; set; }
        public ProductRequestParameters RequestParamters { get; set; }
    }
}
