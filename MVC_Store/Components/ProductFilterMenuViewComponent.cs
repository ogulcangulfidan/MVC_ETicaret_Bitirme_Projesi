using Microsoft.AspNetCore.Mvc;

namespace MVC_Store.Components
{
    public class ProductFilterMenuViewComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
