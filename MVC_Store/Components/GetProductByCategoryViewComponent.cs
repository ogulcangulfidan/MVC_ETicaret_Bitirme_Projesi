using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class GetProductByCategoryViewComponent: ViewComponent
    {
        private readonly IServiceManager _serviceManager;
        public GetProductByCategoryViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public string Invoke(int CategoryId)
        {
            return _serviceManager.Products.GetProdcutWithCategory(CategoryId).ToString();
           
        }

    }
}
