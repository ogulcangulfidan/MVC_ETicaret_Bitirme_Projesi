using System.ComponentModel.DataAnnotations;

namespace MVC_Store.Models
{
    public class LoginModel
    {
        private string _returnUrl;
        [Required(ErrorMessage ="Ad Alanı Zorunludur")]
        public string? Name { get; set; }
        [Required(ErrorMessage ="Şifre Alanı Gerekli")]
        public string? Password { get; set; }

        //Encapsulation
        public string ReturnUrl {
            get {
                if (_returnUrl is null)
                {
                    return  _returnUrl="/";
                }
                else
                {
                    return _returnUrl;
                }

            } 
            set {
                _returnUrl = value;
            
            } }
    }
}
