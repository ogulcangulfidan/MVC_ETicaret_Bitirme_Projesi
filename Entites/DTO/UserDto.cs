using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.DTO
{
    public record UserDto
    {
        [DataType(DataType.Text)]
        [Required(ErrorMessage ="Kullanıcı Adı gerekli")]
        public string? UserName { get; set; }

        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage ="Email alanı gerekli")]
        public string? Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage ="Telefon Numarası gerekli")]
        public string? PhoneNumber { get; set; }

        public HashSet<String> Roles { get; set; } = new();
    }
}
