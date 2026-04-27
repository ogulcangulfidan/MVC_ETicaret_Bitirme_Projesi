using Entites.DTO;
using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public ProductController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;

        }
        public IActionResult Index()
        {
            var products = _serviceManager.Products.GetAllProduct(false);
            return View(products);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = GetSelectList();
            return View(new ProductDtoForInsertion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] ProductDtoForInsertion productDto,IFormFile file)
        {
            if (ModelState.IsValid)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", file.FileName);
                using (var stream=new FileStream(path,FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                productDto.ImageUrl = String.Concat("/img/", file.FileName);
                _serviceManager.Products.Add(productDto);
                return RedirectToAction("Index");
            }
            return View(productDto);
        }

        private ProductDtoForUpdate? GetOneProductMethodDto(int id,bool trackChanges)
        {
            var productDto = _serviceManager.Products.GetoneProductDto(id, false);
            return productDto;
        }

        public IActionResult Update([FromRoute(Name ="id")]int id)
        {
            ViewBag.Categories = GetSelectList();
            var productDto = GetOneProductMethodDto(id, false);

            return View(productDto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] ProductDtoForUpdate productDto,IFormFile file)
        {
            if (ModelState.IsValid)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", file.FileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);


                };
                productDto.ImageUrl = String.Concat("/img/", file.FileName);
                _serviceManager.Products.Update(productDto);
                return RedirectToAction("Index");
            }
            return View(productDto);
        }

        public IActionResult Delete([FromRoute(Name ="id")] int id)
        {
            _serviceManager.Products.Delete(id);
            return RedirectToAction("Index");
        }

        private SelectList GetSelectList()
        {
            var categories = _serviceManager.Categories.GetAllCategories(false);
            return new SelectList(categories, "CategoryId", "Name");
        }
    }
}
