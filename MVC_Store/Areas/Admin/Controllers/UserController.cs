using Entites.DTO;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public UserController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public IActionResult Index()
        {
            var users = _serviceManager.Auth.GetAllUser();
            return View(users);
        }


        public ViewResult Create()
        {
            return View(new UserDtoForCreation()
            {
                Roles=new HashSet<string>(
                    _serviceManager.Auth
                    .Roles
                    .Select(r=>r.Name)
                    .ToList())   ///Rolleri string listesi halinde almak iin bu şekilde tanımladık...
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserDtoForCreation user) {
           var result=await _serviceManager.Auth.CreateUser(user);
            if (ModelState.IsValid) {
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }               
            }
            return View(user);
        }
    }
}
