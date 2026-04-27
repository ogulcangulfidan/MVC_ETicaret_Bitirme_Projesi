using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class ProductSummaryViewComponent:ViewComponent
    {
        private readonly IServiceManager _manager;
        public ProductSummaryViewComponent(IServiceManager manager)
        {
            _manager = manager;
        }

        public string Invoke()
        {
            return _manager.Products.GetAllProduct(false).Count().ToString();
        }
    }
}
