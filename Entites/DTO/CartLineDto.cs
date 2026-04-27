using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.DTO
{
    public class CartLineDto
    {
        public CartItemDto Product { get; set; }
        public int Quantites { get; set; }
    }
}
