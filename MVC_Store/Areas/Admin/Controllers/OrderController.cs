using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IServiceManager _manager;

        public OrderController(IServiceManager manager)
        {
            _manager = manager;
        }
        public IActionResult Index()
        {
            var orders = _manager.Orders.Orders;
            return View(orders);
        }

        public IActionResult Complete(int id)
        {
           _manager.Orders.Complete(id);
            return RedirectToAction("Index");
        }
    }
}
