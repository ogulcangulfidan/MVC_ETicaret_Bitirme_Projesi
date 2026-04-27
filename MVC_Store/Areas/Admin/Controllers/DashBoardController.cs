using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Store.Models;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashBoardController : Controller
    {
        private readonly IServiceManager _serviceManager;
        private readonly UserManager<IdentityUser> _userManager;

        public DashBoardController(IServiceManager serviceManager, UserManager<IdentityUser> userManager)
        {
            _serviceManager = serviceManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var dashboard = new DashBoardViewModel
            {
                TotalCategories = _serviceManager.Categories.GetAllCategories(false).Count(),
                TotalOrders=_serviceManager.Orders.Orders.Count(),
                TotalProducts=_serviceManager.Products.GetAllProduct(false).Count(),
                TotalUsers=_userManager.Users.Count()
            };
            return View(dashboard);
        }
    }
}
