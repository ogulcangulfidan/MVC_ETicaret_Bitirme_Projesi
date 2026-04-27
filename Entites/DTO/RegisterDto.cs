using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.DTO
{
    public record RegisterDto
    {
        [Required(ErrorMessage ="Ad Alanı Zorunlu")]
        public String? Name { get; init; }

        [Required(ErrorMessage ="Mail Alanı zorunlu")]
        public String? Email { get; init; }

        [Required(ErrorMessage ="Şifre Alanı zorunlu")]
        public String? Password { get; init; }
    }
}
