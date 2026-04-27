using Entites.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepositoryManager _repositoryManager;
        public OrderService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public IEnumerable<Order> Orders => _repositoryManager.Orders.Orders.ToList();

        public void Complete(int id)
        {
            _repositoryManager.Orders.Complete(id);
            _repositoryManager.Save();
        }

        public Order? GetOneOrder(int id)=>_repositoryManager.Orders.GetOneOrder(id);

        public int NumberofInProgress(int id) => _repositoryManager.Orders.NumberofInProgress;

        public void SaveOrder(Order order)
        {
            _repositoryManager.Orders.SaveOrder(order);
            _repositoryManager.Save();
        }
    }
}
