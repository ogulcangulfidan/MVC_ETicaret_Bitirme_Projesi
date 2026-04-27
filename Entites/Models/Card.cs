using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.Models
{
    public class Card
    {
        public List<CartLine> Lines { get; set; }
        public Card()
        {
            Lines = new List<CartLine>();
        }

        public virtual void AddItem(Product product, int quanities)
        {
            CartLine? line = Lines.Where(l => l.Product.ProductId.Equals(product.ProductId)).FirstOrDefault();
            if (line is not null)
            {
                line.Quantites += quanities;
            }
            else
            {
                CartLine cartLine = new CartLine
                {
                    Product = product,
                    Quantites = quanities
                };
                Lines.Add(cartLine);
            }
           



        }

        public virtual void RemoveItem(Product product)
        {
            CartLine? cartLine = Lines.Where(l => l.Product.ProductId.Equals(product.ProductId)).FirstOrDefault();
            if (cartLine is not null)
            {

                Lines.Remove(cartLine);
            }
        }
        public decimal GetTotalPrice() => Lines.Sum(l => l.Product?.Price * l.Quantites ?? 0);

        public virtual void ClearItems()
        {
            Lines.Clear();
        }
    }
}
