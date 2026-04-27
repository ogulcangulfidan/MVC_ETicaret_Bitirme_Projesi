using Entites.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public sealed class OrderRepository : RepositoryBase<Order>,IOrderRepository
    {
        public OrderRepository(RepositoryContext context) : base(context)
        {

        }

        public IQueryable<Order> Orders => _context.Orders
            .Include(o=>o.Lines)
            .ThenInclude(o=>o.Product)
            .OrderBy(o=>o.Shipped)
            .ThenByDescending(o=>o.OrderId);//ilk arama değerindeki ifadeleri ikinci bir aramaya sokarak daha anlamlı ifadeler döndürür.

        int IOrderRepository.NumberofInProgress => _context.Orders.Count(o => o.Shipped.Equals(false));

        public void Complete(int id)
        {
            var order = FindById(o => o.OrderId.Equals(id), true);
            if (order is null)
            {
                throw new Exception("Maalesef sipariş yok");
            }
            else
            {
                order.Shipped = true;
            }

                
            //Service te Save Edicem.
           // _context.SaveChanges();
        }

        public Order? GetOneOrder(int id)
        {
            return FindById(o => o.OrderId.Equals(id), false);
        }

       

        public void SaveOrder(Order order)
        {
            //Burada order'ı eklerken ilişkili olan ürünlerin de eklenmesi gerekiyor. Aksi takdirde ürünler veritabanında bulunmaz ve hata alınır.
            _context.AttachRange(order.Lines.Select(p => p.Product));
            if(order.OrderId==0)
                _context.Orders.Add(order);
            //Service te Save Edicem.
            //_context.SaveChanges();
        }
    }
}
