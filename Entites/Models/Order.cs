using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public ICollection<CartLine> Lines { get; set; } = new List<CartLine>();

        [Required(ErrorMessage ="Ad Alanı Zorunludur")]
        public string? Name { get; set; }

        [Required(ErrorMessage ="Line 1 zorunludur")]
        public string? Line1 { get; set; }

        public string? Line2 { get; set; }

        public string? Line3 { get; set; }
        public string? City { get; set; }
        public bool GitfWrap { get; set; }
        public bool Shipped { get; set; }

        public DateTime OrdereAt { get; set; } = DateTime.Now;


    }
}
