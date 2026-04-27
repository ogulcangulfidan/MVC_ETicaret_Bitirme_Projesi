using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Components
{
    public class CategoriesMenuViewComponent:ViewComponent
    {
        private readonly IServiceManager _serviceManager;
        public CategoriesMenuViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IViewComponentResult Invoke()
        {
            IEnumerable<Category> categories = _serviceManager.Categories.GetAllCategories(false);
            return View(categories);
        }
    }
}
