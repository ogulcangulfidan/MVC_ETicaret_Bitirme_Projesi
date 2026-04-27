using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class FooterProductViewComponent:ViewComponent
    {
        private readonly IServiceManager _serviceManager;
        public FooterProductViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public IViewComponentResult Invoke()
        {
            var products = _serviceManager.Products.GetProductForFotter();
            return View(products);
        }
    }
}
