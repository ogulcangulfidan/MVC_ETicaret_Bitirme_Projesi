using Entites.Models;
using Microsoft.AspNetCore.Mvc;
using MVC_Store.Models;
using Services.Contracts;

namespace MVC_Store.Controllers
{
    public class CommentController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public CommentController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("AddComment")]
        public IActionResult AddComment(int productId,string customerName,string commentText)
        {
            if (productId < 0)
            {
                TempData["Error"] = "Id Alanı gelmiyor";
            }
            try
            {
                if (string.IsNullOrEmpty(customerName) && string.IsNullOrEmpty(commentText))
                {
                    TempData["Error"] = "Bu alanlar Boş Bırakılamaz";
                    return RedirectToAction("Details", "Product", new {id=productId});
                }

                var comment = new Comment
                {
                    ProductId = productId,
                    Content = commentText,
                    Customer = customerName,
                    Date = DateTime.Now,
                };

                _serviceManager.Comments.AddComment(comment);
                TempData["Success"] = "Yorumunuz Başarıyla Eklendi";
                return RedirectToAction("Details", "Product", new { id = productId });

            }
            catch (Exception ex) {
                TempData["Error"] = "Maalesef Bir Hata Oluştu";
                return RedirectToAction("Details", "Product", new { id = productId });

            }

           


        }

    }
}
