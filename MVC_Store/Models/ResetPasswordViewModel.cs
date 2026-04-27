using System.ComponentModel.DataAnnotations;

namespace MVC_Store.Models
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = "";
        public string Token { get; set; } = "";

        [Required,MaxLength(6)]
        public string NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
        public string ConfirmedPassword { get; set; } = "";
    }
}
