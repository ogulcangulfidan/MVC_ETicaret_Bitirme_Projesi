using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Entites.Models;
namespace Repositories.Extensions
{
    public static class ProductRepositoryExtension
    {
        //This Anahtar sözcüğü ile başlayan ifadeler genişlettiğimiz ifadelerdir.
        public static IQueryable<Product> FilteredByCategory(this IQueryable<Product> products,int? categoryId)
        {
           return   categoryId is null  ?
               products: products.Where(p => p.CategoryId.Equals(categoryId));
        } 

        public static IQueryable<Product> FilteredByName(this IQueryable<Product> products,string? SearchTerm)
        {
            if (SearchTerm is null)
            {
                return products;
            }
            else
            {
                return products.Where(p => p.Name.ToLower().Equals(SearchTerm.ToLower()));
            }
        }

        public static IQueryable<Product> FilteredByPrice(this IQueryable<Product> products,decimal? minPrice,decimal ? maxPrice,bool isValid)
        {
            if (isValid)
            {
                return products.Where(p=>p.Price>=minPrice && p.Price<=maxPrice);
            }
            else
            {
                return products;
            }
        }

       
    }
}
