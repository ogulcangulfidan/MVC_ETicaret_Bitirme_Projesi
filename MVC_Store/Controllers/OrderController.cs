using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using Entites.Models;
namespace MVC_Store.Controllers
{
    public class OrderController : Controller
    {
        private IServiceManager _manager;
        public Card _card;

        public OrderController(IServiceManager manager, Card card)
        {
            _manager = manager;
            _card = card;
        }

        public ViewResult Checkout()
        {
            var sehirler = new List<string>
            {
                "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin",
        "Aydın", "Balıkesir", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", 
        "İstanbul","İzmir",
        "Zonguldak", "Aksaray", "Bayburt", "Karaman", "Kırıkkale", "Batman", "Şırnak",
        "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye", "Düzce"
            };
            ViewBag.Sehirler = sehirler;
            return View(new Order());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut([FromForm] Order order)
        {
            if (_card.Lines.Count == 0) {

                ModelState.AddModelError("", "Sepet Boş");
            }

            if (ModelState.IsValid)
            {
                //Sepetteki ürünleri siprişlere verdik.
                order.Lines = _card.Lines.ToArray();
                //Siparişi kaydettik
                _manager.Orders.SaveOrder(order);
                //Card nesnesini temizledik.Çünkü Yukarıdaki şlemden sonra artık Cardın Tutulmasına gerek kalmadı.
                _card.ClearItems();
                return RedirectToPage("/Complete", new { OrderId = order.OrderId });
            }
            return View(order);
        }
    }
}
