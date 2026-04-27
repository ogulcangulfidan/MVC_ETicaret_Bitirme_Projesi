using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entites.DTO
{
    public class CartDto
    {
        public List<CartLineDto> Lines { get; set; }
        public CartDto()
        {
            Lines=new List<CartLineDto>();
        }

        public void AddItem(CartItemDto product, int quanities)
        {
            CartLineDto? line = Lines.Where(l => l.Product.ProductId.Equals(product.ProductId)).FirstOrDefault();
            if (line is not null)
            {
                line.Quantites += quanities;
            }
            else
            {
                CartLineDto cartLine = new CartLineDto
                {
                    Product = product, 
                    Quantites = quanities
                };
                Lines.Add(cartLine);
            }




        }

        public void RemoveItem(CartItemDto product)
        {
            CartLineDto? cartLine = Lines.Where(l => l.Product.ProductId.Equals(product.ProductId)).FirstOrDefault();
            if (cartLine is not null)
            {

                Lines.Remove(cartLine);
            }
        }
        public decimal GetTotalPrice() => Lines.Sum(l => l.Product?.Price * l.Quantites ?? 0);

        public void ClearItems()
        {
            Lines.Clear();
        }
    }
}
