using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public RoleController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IActionResult Index()
        {
            var roles = _serviceManager.Auth.Roles.ToList();
            return View(roles);
        }
    }
}
