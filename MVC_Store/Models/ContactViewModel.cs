using System.ComponentModel.DataAnnotations;

namespace MVC_Store.Models
{
    //İletişim sayfası Modeli
    public class ContactViewModel
    {
        [DataType(DataType.Text)]
        public string? Name { get; set; } = string.Empty;
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        public string? Subject { get; set; } = string.Empty;

        [DataType(DataType.Text)]
        public string? Message { get; set; } = string.Empty;
    }
}
