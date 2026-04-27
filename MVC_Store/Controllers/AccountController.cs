using Entites.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using MVC_Store.Infrastructure.MailSender;
using MVC_Store.Models;
using System.Threading.Tasks;

namespace MVC_Store.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;//Kullanıcılar ile ilgili işlemleri tutar.
        private readonly SignInManager<IdentityUser> _signInManager;//Oturum Açmış kullanıcılar ile ilgili işlemleri tutar.
        private readonly IEmailService _emailservice;
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager,IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailservice = emailService;
        }
        //Hangi sayfada Kayıt olduysak o sayfada kalmamızı sağlayacak.
        public IActionResult Login([FromQuery(Name ="ReturnUrl")] string ReturnUrl)
        {
            return View(new LoginModel
            {
                ReturnUrl = ReturnUrl,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //Usermanaager clası asenkron methodlar içeriri bu yüzden Controllerı asenkreon yapıya çeviririz
        public async Task<IActionResult> Login([FromForm] LoginModel model)
        {
            if (ModelState.IsValid)
            {
                IdentityUser user = await _userManager.FindByNameAsync(model.Name);

                if (user is not null)
                {
                    //Eğer daha önce oturum açmışşa logout eder.
                    await _signInManager.SignOutAsync();
                    //Eğer kullanıcı ve şifre uyuşursa Yönlendir...
                    if((await _signInManager.PasswordSignInAsync(user, model.Password, false, false)).Succeeded)
                    {
                        return Redirect(model.ReturnUrl ?? "/");
                    }
                }
                //Eğer user Yanlış ise işşletilecek kod bloğu
                ModelState.AddModelError("", "Geçersiz Kullanıcı Adı veya Şifre");
            }
            return View();
        }

        //Çıkış yap Alanı
        public async Task<IActionResult> Logout([FromQuery(Name ="ReturnUrl")] string ReturnUrl="/")
        {
            await _signInManager.SignOutAsync();
            return Redirect(ReturnUrl);
        }

        public ViewResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromForm] RegisterDto registerDto)
        {
            var user = new IdentityUser
            {
                UserName = registerDto.Name,
                Email = registerDto.Email
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
            {
                var roleresult = await _userManager.AddToRoleAsync(user, "User");
                if (roleresult.Succeeded)
                {
                    //Login olduktan sonra return url sormasın diye ekledim...
                    return RedirectToAction("Login", new {Returnurl="/"});
                }
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            

            return View();
        }

        [HttpGet]
        public ViewResult ForgetPassword() => View(new ForgetPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword([FromForm] string email)
        {
            var user = await  _userManager.FindByEmailAsync(email);
            if (user == null) {
                throw new Exception("Email Bulunamadı");            
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var resetlink = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);

            await _emailservice.SendPasswordResetEmailAsync(user.Email!, resetlink!);
            return RedirectToAction("ForgetPasswordConfirmed");
        }

        [HttpGet]
        public IActionResult ResetPassword(string email,string token)
        {
            return View(new ResetPasswordViewModel()
            {
                Email=email,
                Token=token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordViewModel resetpassword)
        {
            if (!ModelState.IsValid) return View(resetpassword);
            var user = await _userManager.FindByEmailAsync(resetpassword.Email);
            if (user == null)
            {
                throw new Exception("Email Adresi bulunamadı ResetPassword");
            }
            var result = await _userManager.ResetPasswordAsync(user, resetpassword.Token,resetpassword.NewPassword);

            if (result.Succeeded)
            {
               return RedirectToAction("Login", new {ReturnUrl="/"});
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(resetpassword);
        }

        public ViewResult ForgetPasswordConfirmed()
        {
            return View();
        }
    }
}
