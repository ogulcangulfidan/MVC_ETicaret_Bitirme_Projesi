using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MimeKit;
using MVC_Store.Models;

namespace MVC_Store.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public ContactViewModel ContactData { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(ContactData.Name, ContactData.Email));
                message.To.Add(new MailboxAddress("Destek Ekibi", "destek@eticaret.com"));
                message.Subject = ContactData.Subject;
                message.Body = new TextPart("plain")
                {
                    Text = $"Gönderen:{ContactData.Name}\nEmail:{ContactData.Email}\nMesaj={ContactData.Message}"
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync("sandbox.smtp.mailtrap.io", 2525, MailKit.Security.SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync("066509f75cb4dd", "43d3707662b3b4");

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
                TempData["SucessMessage"] = "Mesajýnýz Baþarýyla Gönderildi";
                return RedirectToPage("Contact");

            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", "Maalesef Gönderme baþarýsýz");
                Console.WriteLine(ex.Message);
                return Page();
            }
        }
    }
}
