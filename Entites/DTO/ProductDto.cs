using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.DTO
{
    public record ProductDto
    {
        public int ProductId { get; init; }
        public string? Name { get; init; }
        public decimal Price { get; init; }
        public string? Summary { get; set; }
        public string? ImageUrl { get; set; }

        //F.K
        public int? CategoryId { get; init; }
    }
}
