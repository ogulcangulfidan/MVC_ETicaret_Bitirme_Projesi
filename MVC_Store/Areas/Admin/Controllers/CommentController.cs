using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace MVC_Store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CommentController : Controller
    {
        private readonly IServiceManager _manager;
        public CommentController(IServiceManager manager)
        {
            _manager = manager;
        }
        public IActionResult Index()
        {
            var comments = _manager.Comments.GetComments();
            return View(comments);
        }
        public IActionResult Delete(int id)
        {
            _manager.Comments.DeleteComment(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
