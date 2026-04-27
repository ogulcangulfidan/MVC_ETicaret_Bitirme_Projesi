using Entites.DTO;
using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public CategoryController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public IActionResult Index()
        {
            var categories = _serviceManager.Categories.GetAllCategories(false);
            return View(categories);
        }

        public IActionResult Update([FromRoute(Name ="id")]int id )
        {
            var category = _serviceManager.Categories.GetOneCategory(id, false);
            return View(category);
        }

        [HttpPost]
        public IActionResult Update([FromForm] Category category)
        {
            if (ModelState.IsValid)
            {
                _serviceManager.Categories.Update(category);
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Create()
        {
            return View(new CategoryDtoForInsertion());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] CategoryDtoForInsertion categoryDto)
        {
            if (ModelState.IsValid)
            {
                _serviceManager.Categories.AddCategoryDto(categoryDto);
                return RedirectToAction("Index"); 
            }
            return View(categoryDto);
        }

        public IActionResult Delete([FromRoute(Name ="id")] int id)
        {
            _serviceManager.Categories.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
