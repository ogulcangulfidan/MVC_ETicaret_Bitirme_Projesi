using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class ShowCaseViewComponent:ViewComponent
    {
        private readonly IServiceManager _manager;
        public ShowCaseViewComponent(IServiceManager manager)
        {
            _manager = manager;
        }

        public IViewComponentResult Invoke()
        {
            var products = _manager.Products.GetShowCaseProduct(false);
            return View(products);
        }
    }
}
