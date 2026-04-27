using Entites.RequsetParameters;
using Microsoft.AspNetCore.Mvc;
using MVC_Store.Models;
using Services.Contracts;

namespace MVC_Store.Controllers
{
    public class ProductController : Controller
    {
        private readonly IServiceManager _serviceManager;
        public ProductController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        public IActionResult Index([FromQuery] ProductRequestParameters parameters)
        {
            
             var filteredproducts = _serviceManager.Products.GetAllProductWithDetails(parameters);
            //Filtrelenmiş Toplam Ürün Sayısı
            var totalItems = _serviceManager.Products.GetAllProductWithDetails(parameters).Count();

            //Ürünleri önce veri tabanından çekip daha sonra filtrelenmeye hazır hale getirdik >Ör 10 tane ürün varsa Pagesize değeri kadar al dedik.
            var pagedProducts = filteredproducts.OrderBy(p => p.ProductId)
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize);


            var model = new ProductListViewModel
            {
                Products = pagedProducts,
                PageInfo = new PageInfo
                {
                    CurrentPage = parameters.PageNumber,
                    TotalItems = totalItems,
                    ItemsPerPage = parameters.PageSize,
                },
                RequestParamters = parameters
            };
                
            
            return View(model);
            //var parameters=new ProductRequestParameters { CategoryId = categoryId };
           
        }

        public IActionResult Details(int id)
        {
            if (id < 0)
            {
                return RedirectToAction("Index");
            }
           
            var comments= _serviceManager.Products.GetProductWithComments(id);
            var productDetail = _serviceManager.Products.GetOneProduct(id, false);

            if (productDetail is null)
            {
                return RedirectToAction("Index");
            }
            var formattedComments = comments.Comments.Select(
                c => new
                {
                    c.Id,
                    c.Customer,
                    c.Content,
                    RelativeTime = GetRelativeTime(c.Date)
                }
            );
            ProductDetailViewModel product = new ProductDetailViewModel()
            {
                ProductDetail = productDetail,
                ProductComments=comments
            };
            ViewBag.FormattedComments= formattedComments;
            return View(product);
        }

        private string GetRelativeTime(DateTime reviw) {
            TimeSpan timeSpan = DateTime.Now - reviw;
            if (timeSpan.TotalSeconds<60)
            {
                return "Şimdi";
            }

            if (timeSpan.TotalMinutes<60)
            {
                return $"{(int)timeSpan.TotalMinutes} dakika önce";
            }

            if (timeSpan.TotalHours<24)
            {
                return $"{(int)timeSpan.TotalHours} saat önce";
            }

            if (timeSpan.TotalDays<7)
            {
                return $"{(int)timeSpan.TotalDays} gün önce";
            }

            if (timeSpan.TotalDays < 30)
            {
                return $"{(int)timeSpan.TotalDays/7} hafta önce";
            }

            if (timeSpan.TotalDays<365)
            {
                return $"{(int)timeSpan.TotalDays/30} ay önce";
            }

            return $"{(int)timeSpan.TotalDays / 365} yıl önce";
        }
    }
}
