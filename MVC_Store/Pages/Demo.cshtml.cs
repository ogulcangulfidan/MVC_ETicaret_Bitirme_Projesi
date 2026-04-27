using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MVC_Store.Pages
{
    public class DemoModel : PageModel
    {
        public string? FullName => HttpContext.Session.GetString("name") ?? "NoName";
        public void OnGet()
        {
        }

        public void OnPost([FromForm] string Ad)
        {
            // FullName = Ad;
            HttpContext.Session.SetString("name", Ad);

        }
    }
}
