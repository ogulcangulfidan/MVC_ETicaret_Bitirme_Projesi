using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entites.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Summary { get; set; }
        public string? ImageUrl { get; set; }
        public bool ShowCase { get; set; }

        //F.K
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public IEnumerable<Comment>? Comments { get; set; }
    }
}
