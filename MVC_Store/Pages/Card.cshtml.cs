using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Entites.Models;

using Services.Contracts;
using AspNetCoreGeneratedDocument;
using MVC_Store.Infrastructure.Extensions;
namespace MVC_Store.Pages
{
    public class CardModel : PageModel
    {
        public Card Cart { get; set; }
        public string ReturnUrl { get; set; } = "/";

        private readonly IServiceManager _serviceManager;
        public CardModel(IServiceManager serviceManager,Card cardProvider)
        {
            _serviceManager = serviceManager;
            Cart = cardProvider;

        }
        public void OnGet(string returnurl)
        {
            ReturnUrl = returnurl ?? "/";
            //Eðer Card Session varsa Session Getir Yoksa Yeni bir Card nesnesi oluþtur
           //Artýk program.cs den çözdüðmümüz için bu satýra gerek kalmadý.
           // Cart = HttpContext.Session.GetJson<Card>("cart") ?? new Card();
        }

        public IActionResult OnPost(int productId, string returnUrl)
        {
            try
            {
                var product = _serviceManager.Products.GetOneProduct(productId, false);
                if (product is not null)
                {
                    //Progra.cs den çözüldüðü için bu satýra gerek kalmadý,
                    //Cart = HttpContext.Session.GetJson<Card>("cart") ?? new Card();
                    //var productDto = new CartItemDto
                    //{
                    //    ProductId = product.ProductId,
                    //    Name = product.Name,
                    //    Price = product.Price,
                    //};
                    Cart.AddItem(product, 1);
                    //Program.cs den çalýþtýðý için bu satýra gerek kalmadý.
                    //HttpContext.Session.SetJson<Card>("cart", Cart);
                    

                }
                return RedirectToPage(new {returnUrl=returnUrl});
            }
            catch (Exception ex)

            {
                System.Diagnostics.Debug.WriteLine($"HATA: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"MESSAGE: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"STACKTRACE: {ex.StackTrace}");
                throw; // Detaylý error sayfasý görmek için
            }

            return Page();

        }

        public IActionResult OnPostRemove(int id, string ReturnUrl)
        {
            //Cart = HttpContext.Session.GetJson<Card>("cart") ?? new Card();
            Cart.RemoveItem(Cart.Lines.Where(p => p.Product.ProductId.Equals(id)).FirstOrDefault().Product);
            //HttpContext.Session.SetJson<Card>("cart", Cart);
            return Page();
        }
    }
}
